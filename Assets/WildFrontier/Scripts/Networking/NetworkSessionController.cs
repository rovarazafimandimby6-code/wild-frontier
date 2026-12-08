using System;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

namespace WildFrontier.Networking
{
    /// <summary>
    /// Relay-backed online session entry point. The solo game does not initialize
    /// Unity Services or create a NetworkManager unless the player chooses online play.
    /// </summary>
    public sealed class NetworkSessionController : MonoBehaviour
    {
        private const int MaximumPlayers = 8;
        private const string RelayConnectionType = "dtls";

        public static NetworkSessionController Instance { get; private set; }
        public event Action<string> StatusChanged;

        public string JoinCode { get; private set; } = string.Empty;
        public bool IsBusy { get; private set; }

        private NetworkManager networkManager;
        private UnityTransport transport;
        private WildFrontier.World.LocalGameSaveManager localSaveManager;
        private WildFrontier.Survival.SurvivalNeedsController localNeedsController;
        private WildFrontier.Survival.SurvivalConditionController localConditionController;
        private WildFrontier.Survival.SurvivalExposureController localExposureController;
        private WildFrontier.Survival.SurvivalInventory localInventory;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }
            Instance = this;
            localSaveManager = GetComponent<WildFrontier.World.LocalGameSaveManager>();
            localNeedsController = GetComponent<WildFrontier.Survival.SurvivalNeedsController>();
            localConditionController = GetComponent<WildFrontier.Survival.SurvivalConditionController>();
            localExposureController = GetComponent<WildFrontier.Survival.SurvivalExposureController>();
            localInventory = GetComponent<WildFrontier.Survival.SurvivalInventory>();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                ShutdownNetwork();
                if (localSaveManager != null) localSaveManager.SetOnlineSessionActive(false);
                SetLocalSurvivalSessionActive(false);
                if (localConditionController != null) localConditionController.SetOnlineSessionActive(false);
                if (localExposureController != null) localExposureController.SetOnlineSessionActive(false);
                Instance = null;
            }
            UnsubscribeNetworkEvents();
        }

        public async void StartHostSession()
        {
            if (IsBusy || IsSessionActive()) return;
            IsBusy = true;
            SetStatus("Initialisation des services en ligne…");
            try
            {
                await InitializeServices();
                Allocation allocation = await RelayService.Instance.CreateAllocationAsync(MaximumPlayers - 1);
                JoinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
                EnsureNetworkManager();
                if (localSaveManager != null) localSaveManager.SetOnlineSessionActive(true);
                SetLocalSurvivalSessionActive(true);
                if (localConditionController != null) localConditionController.SetOnlineSessionActive(true);
                if (localExposureController != null) localExposureController.SetOnlineSessionActive(true);
                transport.SetRelayServerData(new RelayServerData(allocation, RelayConnectionType));
                if (!networkManager.StartHost())
                    throw new InvalidOperationException("Le démarrage de l'hôte a échoué.");
                SubscribeNetworkEvents();
                SetStatus("Partie créée. Code d'invitation : " + JoinCode);
            }
            catch (Exception exception)
            {
                JoinCode = string.Empty;
                SetStatus("Connexion impossible : " + exception.Message);
                ShutdownNetwork();
                if (localSaveManager != null) localSaveManager.SetOnlineSessionActive(false);
                SetLocalSurvivalSessionActive(false);
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async void JoinSession(string joinCode)
        {
            if (IsBusy || IsSessionActive()) return;
            string sanitizedCode = string.IsNullOrWhiteSpace(joinCode)
                ? string.Empty : joinCode.Trim().Replace(" ", string.Empty).ToUpperInvariant();
            if (sanitizedCode.Length < 4 || sanitizedCode.Length > 16)
            {
                SetStatus("Saisissez un code d'invitation valide.");
                return;
            }

            IsBusy = true;
            SetStatus("Recherche de la partie…");
            try
            {
                await InitializeServices();
                JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(sanitizedCode);
                EnsureNetworkManager();
                if (localSaveManager != null) localSaveManager.SetOnlineSessionActive(true);
                SetLocalSurvivalSessionActive(true);
                transport.SetRelayServerData(new RelayServerData(allocation, RelayConnectionType));
                if (!networkManager.StartClient())
                    throw new InvalidOperationException("La connexion au serveur a échoué.");
                JoinCode = sanitizedCode;
                SubscribeNetworkEvents();
                SetStatus("Connexion à la partie…");
            }
            catch (Exception exception)
            {
                JoinCode = string.Empty;
                SetStatus("Impossible de rejoindre : " + exception.Message);
                ShutdownNetwork();
                if (localSaveManager != null) localSaveManager.SetOnlineSessionActive(false);
                SetLocalSurvivalSessionActive(false);
            }
            finally
            {
                IsBusy = false;
            }
        }

        public void LeaveSession()
        {
            ShutdownNetwork();
            if (localSaveManager != null) localSaveManager.SetOnlineSessionActive(false);
            SetLocalSurvivalSessionActive(false);
            JoinCode = string.Empty;
            SetStatus("Vous avez quitté la partie. Le mode solo reste disponible.");
        }

        private async Task InitializeServices()
        {
            if (UnityServices.State != ServicesInitializationState.Initialized)
                await UnityServices.InitializeAsync();

            if (!AuthenticationService.Instance.IsSignedIn)
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }

        private void EnsureNetworkManager()
        {
            if (networkManager != null) return;

            GameObject prefab = Resources.Load<GameObject>("WildFrontierNetworkPlayer");
            if (prefab == null)
                throw new InvalidOperationException(
                    "Prefab réseau absent. Lancez Wild Frontier > Build First Playable Test Scene dans Unity.");

            GameObject root = new GameObject("Wild Frontier Network Session");
            DontDestroyOnLoad(root);
            transport = root.AddComponent<UnityTransport>();
            networkManager = root.AddComponent<NetworkManager>();
            networkManager.NetworkConfig.NetworkTransport = transport;
            networkManager.NetworkConfig.PlayerPrefab = prefab;
            networkManager.NetworkConfig.MaxConnectedClients = MaximumPlayers;
            networkManager.NetworkConfig.EnableSceneManagement = false;
            networkManager.LogLevel = LogLevel.Normal;
        }

        private void SubscribeNetworkEvents()
        {
            if (networkManager == null) return;
            UnsubscribeNetworkEvents();
            networkManager.OnClientConnectedCallback += OnClientConnected;
            networkManager.OnClientDisconnectCallback += OnClientDisconnected;
        }

        private void UnsubscribeNetworkEvents()
        {
            if (networkManager == null) return;
            networkManager.OnClientConnectedCallback -= OnClientConnected;
            networkManager.OnClientDisconnectCallback -= OnClientDisconnected;
        }

        private void OnClientConnected(ulong clientId)
        {
            if (networkManager == null) return;
            SetStatus("Joueurs connectés : " + networkManager.ConnectedClientsIds.Count +
                "/" + MaximumPlayers + (string.IsNullOrEmpty(JoinCode) ? "" : "  •  Code : " + JoinCode));
        }

        private void OnClientDisconnected(ulong clientId)
        {
            if (networkManager == null) return;
            if (networkManager.IsClient && clientId == networkManager.LocalClientId)
            {
                ShutdownNetwork();
                if (localSaveManager != null) localSaveManager.SetOnlineSessionActive(false);
                SetLocalSurvivalSessionActive(false);
                JoinCode = string.Empty;
                SetStatus("Connexion perdue. Votre état solo a été restauré.");
                return;
            }

            SetStatus("Un joueur a quitté la partie. Joueurs restants : " +
                networkManager.ConnectedClientsIds.Count + "/" + MaximumPlayers);
        }

        private void SetLocalSurvivalSessionActive(bool active)
        {
            if (localInventory != null) localInventory.SetOnlineSessionActive(active);
            if (localNeedsController != null) localNeedsController.SetOnlineSessionActive(active);
            if (localConditionController != null) localConditionController.SetOnlineSessionActive(active);
            if (localExposureController != null) localExposureController.SetOnlineSessionActive(active);
        }

        private bool IsSessionActive()
        {
            return networkManager != null && networkManager.IsListening;
        }

        private void ShutdownNetwork()
        {
            UnsubscribeNetworkEvents();
            if (networkManager != null)
            {
                if (networkManager.IsListening) networkManager.Shutdown();
                Destroy(networkManager.gameObject);
            }
            networkManager = null;
            transport = null;
        }

        private void SetStatus(string value)
        {
            StatusChanged?.Invoke(value);
            Debug.Log("[Wild Frontier Online] " + value);
        }
    }
}
