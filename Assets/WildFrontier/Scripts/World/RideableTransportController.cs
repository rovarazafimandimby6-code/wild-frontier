using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using WildFrontier.Player;
using WildFrontier.Combat;
using WildFrontier.Survival;

namespace WildFrontier.World
{
    public enum TransportType { Horse, HorseCart, Plough, Car, Motorcycle }

    /// <summary>Low-cost rideable transport with shared mobile joystick controls.</summary>
    [RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
    public sealed class RideableTransportController : MonoBehaviour
    {
        public static RideableTransportController CurrentMountedVehicle { get; private set; }
        public static readonly List<RideableTransportController> ActiveTransports =
            new List<RideableTransportController>();

        [SerializeField] private TransportType transportType = TransportType.Horse;
        [SerializeField] private float interactionRange = 3.5f;
        [SerializeField] private float acceleration = 5.5f;
        [SerializeField] private float braking = 8f;
        [SerializeField] private float turnRate = 95f;

        private Rigidbody body;
        private Transform player;
        private CharacterController playerController;
        private ThirdPersonPlayerMotor playerMotor;
        private float speed;
        private float steering;
        private Vector2 driveInput;
        private bool mounted;
        private bool visualsBuilt;
        private Button rideButton;
        private Text rideButtonText;
        private readonly List<Transform> rotatingWheels = new List<Transform>();
        private readonly List<Transform> animatedLegs = new List<Transform>();
        private readonly List<GameObject> furrowSegments = new List<GameObject>();
        private static Material furrowMaterial;
        private Vector3 lastFurrowPosition;
        private bool hasFurrowPoint;
        private float animationClock;
        private readonly Dictionary<int, float> collisionCooldowns = new Dictionary<int, float>();
        [SerializeField, Min(0f)] private float collisionDamageThreshold = 4f;
        [SerializeField, Min(0.1f)] private float collisionDamagePerSpeed = 3.5f;
        [SerializeField, Min(0f)] private float maximumCollisionDamage = 45f;
        [SerializeField, Min(0.1f)] private float collisionCooldown = 1.25f;

        public TransportType Type => transportType;
        public bool IsMounted => mounted;

        private void OnValidate()
        {
            collisionDamageThreshold = IsFinite(collisionDamageThreshold)
                ? Mathf.Clamp(collisionDamageThreshold, 0f, 30f) : 4f;
            collisionDamagePerSpeed = IsFinite(collisionDamagePerSpeed)
                ? Mathf.Clamp(collisionDamagePerSpeed, 0.1f, 20f) : 3.5f;
            maximumCollisionDamage = IsFinite(maximumCollisionDamage)
                ? Mathf.Clamp(maximumCollisionDamage, 0f, 200f) : 45f;
            collisionCooldown = IsFinite(collisionCooldown)
                ? Mathf.Clamp(collisionCooldown, 0.1f, 10f) : 1.25f;
        }

        private static bool IsFinite(float value)
        {
            return !float.IsNaN(value) && !float.IsInfinity(value);
        }

        private void OnEnable()
        {
            if (!ActiveTransports.Contains(this)) ActiveTransports.Add(this);
        }

        private void OnDisable()
        {
            ActiveTransports.Remove(this);
            if (mounted) Dismount();
        }

        public void Configure(TransportType type)
        {
            transportType = type;
        }

        private void Start()
        {
            BuildVisuals();
            body = GetComponent<Rigidbody>();
            body.mass = transportType == TransportType.Car ? 950f :
                transportType == TransportType.Motorcycle ? 180f : 95f;
            body.useGravity = true;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.drag = transportType == TransportType.Horse || transportType == TransportType.HorseCart ||
                transportType == TransportType.Plough ? 1.8f : 0.8f;
            BoxCollider collider = GetComponent<BoxCollider>();
            collider.center = transportType == TransportType.HorseCart
                ? new Vector3(0f, 0.72f, -0.38f)
                : transportType == TransportType.Plough
                    ? new Vector3(0f, 0.62f, -0.48f)
                    : new Vector3(0f, 0.65f, 0f);
            collider.size = transportType == TransportType.Car
                ? new Vector3(2.0f, 1.35f, 4.1f)
                : transportType == TransportType.Motorcycle
                    ? new Vector3(0.9f, 1.2f, 2.2f)
                    : transportType == TransportType.Horse
                        ? new Vector3(0.9f, 1.45f, 1.8f)
                        : transportType == TransportType.HorseCart
                            ? new Vector3(2.3f, 1.5f, 4.5f)
                            : new Vector3(1.8f, 1.35f, 4.8f);
            playerMotor = FindObjectOfType<ThirdPersonPlayerMotor>();
            if (playerMotor != null) player = playerMotor.transform;
            CreateRideButton();
        }

        private void Update()
        {
            if (!visualsBuilt) BuildVisuals();
            if (player == null && playerMotor != null) player = playerMotor.transform;
            if (mounted)
            {
                if (player == null) { Dismount(); return; }
                UpdateRideButton(true);
                animationClock += Mathf.Abs(speed) * Time.deltaTime * 2.8f;
                AnimateWheels();
                AnimateHorse();
                return;
            }

            if (player == null) return;
            UpdateRideButton(CurrentMountedVehicle == null && GetNearestAvailable(player.position) == this);
            AnimateWheels();
            AnimateHorse();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision == null || collision.collider == null) return;

            HealthComponent targetHealth = collision.collider.GetComponentInParent<HealthComponent>();
            if (targetHealth == null || !targetHealth.IsAlive) return;

            Transform victim = targetHealth.transform;
            if (victim == transform || victim.IsChildOf(transform)) return;
            if (mounted && player != null &&
                (victim == player || victim.IsChildOf(player))) return;

            float impactSpeed = collision.relativeVelocity.magnitude;
            if (impactSpeed < collisionDamageThreshold) return;

            int victimId = victim.GetInstanceID();
            if (collisionCooldowns.TryGetValue(victimId, out float nextAllowed) &&
                Time.time < nextAllowed) return;
            collisionCooldowns[victimId] = Time.time + collisionCooldown;

            float vehicleScale = transportType == TransportType.Car ? 1.35f :
                transportType == TransportType.Motorcycle ? 1.1f :
                transportType == TransportType.HorseCart ? 0.9f : 0.65f;
            float damage = Mathf.Clamp(
                (impactSpeed - collisionDamageThreshold) * collisionDamagePerSpeed * vehicleScale,
                0f, maximumCollisionDamage);
            if (damage <= 0f) return;

            targetHealth.ApplyDamage(damage);

            PlayerInjuryController injuries =
                victim.GetComponent<PlayerInjuryController>();
            if (injuries == null)
                injuries = victim.GetComponentInParent<PlayerInjuryController>();
            if (injuries != null)
            {
                float severity = Mathf.InverseLerp(
                    collisionDamageThreshold, collisionDamageThreshold + 12f, impactSpeed);
                injuries.ApplyContusion(Mathf.Lerp(0.1f, 0.75f, severity),
                    Mathf.Lerp(12f, 100f, severity));
            }

            if (collisionCooldowns.Count > 32)
            {
                List<int> expired = new List<int>();
                foreach (KeyValuePair<int, float> entry in collisionCooldowns)
                    if (Time.time >= entry.Value) expired.Add(entry.Key);
                for (int i = 0; i < expired.Count; i++)
                    collisionCooldowns.Remove(expired[i]);
            }
        }

        private void FixedUpdate()
        {
            if (!mounted || body == null) return;
            Vector2 input = driveInput;
#if UNITY_EDITOR || UNITY_STANDALONE
            if (input.sqrMagnitude < 0.001f)
                input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
            float forward = Mathf.Clamp(input.y, -1f, 1f);
            float steer = Mathf.Clamp(input.x, -1f, 1f);
            float maxSpeed = GetMaximumSpeed();
            float targetSpeed = forward * maxSpeed;
            float response = Mathf.Abs(forward) > 0.05f ? acceleration : braking;
            speed = Mathf.MoveTowards(speed, targetSpeed, response * Time.fixedDeltaTime);
            if (Mathf.Abs(speed) < 0.04f) speed = 0f;
            if (transportType == TransportType.Plough && Mathf.Abs(speed) > 1.2f)
                CreatePloughFurrow();

            float steerFactor = Mathf.Clamp01(Mathf.Abs(speed) / Mathf.Max(1f, maxSpeed * 0.18f));
            float directionSign = speed < -0.1f ? -1f : 1f;
            float yaw = steer * turnRate * steerFactor * directionSign * Time.fixedDeltaTime;
            Quaternion nextRotation = body.rotation * Quaternion.Euler(0f, yaw, 0f);
            body.MoveRotation(nextRotation);

            Vector3 forwardDirection = nextRotation * Vector3.forward;
            Vector3 planarVelocity = forwardDirection * speed;
            Vector3 currentVelocity = body.velocity;
            body.velocity = new Vector3(planarVelocity.x, currentVelocity.y, planarVelocity.z);
            if (Physics.Raycast(transform.position + Vector3.up * 0.35f, Vector3.down,
                out RaycastHit ground, 1.8f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                float slope = Vector3.Angle(ground.normal, Vector3.up);
                if (slope > 48f) body.velocity = new Vector3(0f, currentVelocity.y, 0f);
            }
        }

        public void SetDriveInput(Vector2 value)
        {
            if (float.IsNaN(value.x) || float.IsInfinity(value.x) ||
                float.IsNaN(value.y) || float.IsInfinity(value.y)) value = Vector2.zero;
            driveInput = Vector2.ClampMagnitude(value, 1f);
        }

        private float GetMaximumSpeed()
        {
            switch (transportType)
            {
                case TransportType.Horse: return 7.2f;
                case TransportType.HorseCart: return 4.8f;
                case TransportType.Plough: return 2.6f;
                case TransportType.Car: return 16f;
                case TransportType.Motorcycle: return 19f;
                default: return 6f;
            }
        }

        private void CreateRideButton()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null) return;
            GameObject buttonObject = new GameObject("Transport Mount Button",
                typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(canvas.transform, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.23f);
            rect.anchorMax = new Vector2(0.5f, 0.23f);
            rect.sizeDelta = new Vector2(270f, 66f);
            Image image = buttonObject.GetComponent<Image>();
            image.color = new Color(0.10f, 0.25f, 0.18f, 0.94f);
            rideButton = buttonObject.GetComponent<Button>();
            rideButton.targetGraphic = image;
            rideButton.onClick.AddListener(ToggleMount);
            GameObject label = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            label.transform.SetParent(buttonObject.transform, false);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            Text text = label.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 22;
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;
            rideButtonText = text;
            buttonObject.SetActive(false);
        }

        private static RideableTransportController GetNearestAvailable(Vector3 position)
        {
            RideableTransportController nearest = null;
            float bestDistance = float.PositiveInfinity;
            for (int i = ActiveTransports.Count - 1; i >= 0; i--)
            {
                RideableTransportController candidate = ActiveTransports[i];
                if (candidate == null || !candidate.isActiveAndEnabled || candidate.mounted) continue;
                float distance = (position - candidate.transform.position).sqrMagnitude;
                float range = Mathf.Max(1f, candidate.interactionRange);
                if (distance <= range * range && distance < bestDistance)
                {
                    bestDistance = distance;
                    nearest = candidate;
                }
            }
            return nearest;
        }

        private void UpdateRideButton(bool visible)
        {
            if (rideButton == null) return;
            bool show = mounted || (visible && CurrentMountedVehicle == null);
            if (rideButton.gameObject.activeSelf != show) rideButton.gameObject.SetActive(show);
            if (show) rideButtonText.text = mounted ? "DESCENDRE" : GetMountLabel();
        }

        private string GetMountLabel()
        {
            switch (transportType)
            {
                case TransportType.Horse: return "MONTER À CHEVAL";
                case TransportType.HorseCart: return "PRENDRE LES RÊNES";
                case TransportType.Plough: return "UTILISER LA CHARRUE";
                case TransportType.Car: return "MONTER EN VOITURE";
                case TransportType.Motorcycle: return "MONTER À MOTO";
                default: return "UTILISER";
            }
        }

        private void ToggleMount()
        {
            if (mounted) { Dismount(); return; }
            if (CurrentMountedVehicle != null || player == null) return;
            Mount();
        }

        private void Mount()
        {
            if (player == null) return;
            CurrentMountedVehicle = this;
            mounted = true;
            playerController = player.GetComponent<CharacterController>();
            playerMotor = player.GetComponent<ThirdPersonPlayerMotor>();
            if (playerMotor != null) playerMotor.enabled = false;
            if (playerController != null) playerController.enabled = false;
            Transform seat = transform.Find("Driver Seat");
            if (seat == null)
            {
                GameObject seatObject = new GameObject("Driver Seat");
                seatObject.transform.SetParent(transform, false);
                seatObject.transform.localPosition = transportType == TransportType.Horse\n                    ? new Vector3(0f, 1.72f, -0.2f)\n                    : transportType == TransportType.HorseCart\n                        ? new Vector3(0f, 1.48f, -1.05f)\n                        : transportType == TransportType.Plough\n                            ? new Vector3(0f, 1.25f, -2.1f)\n                            : transportType == TransportType.Car\n                                ? new Vector3(0f, 1.45f, -0.35f)\n                                : new Vector3(0f, 1.38f, -0.52f);
                seat = seatObject.transform;
            }
            player.SetParent(seat, false);
            playerSeatOffset = Vector3.zero;
            player.localPosition = Vector3.zero;
            player.localRotation = Quaternion.identity;
            speed = 0f;
            driveInput = Vector2.zero;
            if (rideButtonText != null) rideButtonText.text = "DESCENDRE";
        }

        private void Dismount()
        {
            if (!mounted) return;
            mounted = false;
            if (player != null)
            {
                player.SetParent(null, true);
                Vector3 exit = transform.position - transform.forward * 1.8f + transform.right * 1.1f;
                if (Physics.Raycast(exit + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 5f))
                    exit.y = hit.point.y + 0.08f;
                player.position = exit;
                if (playerController != null) playerController.enabled = true;
                if (playerMotor != null) playerMotor.enabled = true;
            }
            driveInput = Vector2.zero;
            speed = 0f;
            if (CurrentMountedVehicle == this) CurrentMountedVehicle = null;
            UpdateRideButton(false);
        }

        private void BuildVisuals()
        {
            if (visualsBuilt) return;
            visualsBuilt = true;
            Color bodyColor = transportType == TransportType.Car ? new Color(0.24f, 0.28f, 0.25f) :
                transportType == TransportType.Motorcycle ? new Color(0.62f, 0.12f, 0.08f) :
                new Color(0.34f, 0.22f, 0.13f);
            if (transportType == TransportType.Horse || transportType == TransportType.HorseCart ||
                transportType == TransportType.Plough)
            {
                BuildHorse(new Vector3(0f, 0f, 0.85f));
                if (transportType == TransportType.HorseCart) BuildCart(bodyColor);
                if (transportType == TransportType.Plough) BuildPlough();
            }
            else if (transportType == TransportType.Car) BuildCar(bodyColor);
            else BuildMotorcycle(bodyColor);
        }

        private void BuildHorse(Vector3 offset)
        {
            Material coat = MakeMaterial(new Color(0.43f, 0.24f, 0.13f));
            Material dark = MakeMaterial(new Color(0.12f, 0.085f, 0.06f));
            Material mane = MakeMaterial(new Color(0.075f, 0.055f, 0.04f));
            AddShape(PrimitiveType.Capsule, "Horse Torso", offset + new Vector3(0f, 1.05f, 0f),
                new Vector3(0.72f, 0.58f, 1.25f), coat);
            AddShape(PrimitiveType.Sphere, "Horse Chest", offset + new Vector3(0f, 1.02f, 0.55f),
                new Vector3(0.76f, 0.72f, 0.6f), coat);
            AddShape(PrimitiveType.Sphere, "Horse Neck", offset + new Vector3(0f, 1.48f, 0.62f),
                new Vector3(0.43f, 0.75f, 0.42f), coat).transform.localRotation = Quaternion.Euler(-22f, 0f, 0f);
            AddShape(PrimitiveType.Sphere, "Horse Head", offset + new Vector3(0f, 1.86f, 0.88f),
                new Vector3(0.38f, 0.48f, 0.43f), coat);
            AddShape(PrimitiveType.Capsule, "Horse Muzzle", offset + new Vector3(0f, 1.68f, 1.12f),
                new Vector3(0.25f, 0.29f, 0.28f), dark);
            AddShape(PrimitiveType.Sphere, "Horse Mane", offset + new Vector3(0f, 1.78f, 0.55f),
                new Vector3(0.22f, 0.55f, 0.48f), mane);
            for (int side=-1;side<=1;side+=2)
                AddShape(PrimitiveType.Cylinder, "Horse Ear", offset + new Vector3(side*0.16f,2.12f,0.82f),
                    new Vector3(0.12f,0.27f,0.12f), dark);
            for (int side=-1;side<=1;side+=2)
            {
                AddShape(PrimitiveType.Sphere, "Horse Eye", offset + new Vector3(side*0.18f,1.92f,1.02f),
                    new Vector3(0.065f,0.065f,0.045f), dark);
                GameObject tail=AddShape(PrimitiveType.Capsule,"Horse Tail",
                    offset+new Vector3(side*0.04f,0.95f,-0.73f),new Vector3(0.12f,0.42f,0.12f),mane);
                tail.transform.localRotation=Quaternion.Euler(18f,0f,side*8f);
            }
            for (int side=-1;side<=1;side+=2)
            for (int fore=0;fore<=1;fore++)
            {
                Vector3 legPos=offset+new Vector3(side*0.24f,0.48f,fore==0?0.48f:-0.48f);
                GameObject leg=AddShape(PrimitiveType.Capsule,"Horse Animated Leg",legPos,
                    new Vector3(0.19f,0.52f,0.2f),coat);
                animatedLegs.Add(leg.transform);
                AddShape(PrimitiveType.Cube,"Horse Hoof",legPos+Vector3.down*0.36f,
                    new Vector3(0.22f,0.13f,0.27f),dark);
            }
        }

        private void BuildCart(Color color)
        {
            Material wood=MakeMaterial(new Color(0.31f,0.20f,0.11f));
            AddShape(PrimitiveType.Cube,"Cart Bed",new Vector3(0f,0.82f,-1.65f),
                new Vector3(1.9f,0.18f,2.0f),wood);
            for(int side=-1;side<=1;side+=2)
            {
                AddShape(PrimitiveType.Cube,"Cart Side",new Vector3(side*0.91f,1.18f,-1.65f),
                    new Vector3(0.12f,0.75f,2.0f),wood);
                GameObject wheel=AddShape(PrimitiveType.Cylinder,"Cart Wheel",
                    new Vector3(side*1.12f,0.65f,-1.55f),new Vector3(0.25f,0.8f,0.8f),MakeMaterial(Color.black));
                wheel.transform.rotation=Quaternion.Euler(0f,0f,90f);
                rotatingWheels.Add(wheel.transform);
            }
            AddShape(PrimitiveType.Cube,"Cart Front Rail",new Vector3(0f,1.18f,-0.67f),
                new Vector3(1.9f,0.15f,0.12f),wood);
            AddShape(PrimitiveType.Cube,"Cart Rear Rail",new Vector3(0f,1.18f,-2.62f),
                new Vector3(1.9f,0.15f,0.12f),wood);
            AddShape(PrimitiveType.Cube,"Cart Driver Bench",new Vector3(0f,1.28f,-1.05f),
                new Vector3(1.2f,0.2f,0.45f),wood);
        }

        private void CreatePloughFurrow()
        {
            Vector3 rear = transform.position - transform.forward * 2.55f;
            if (hasFurrowPoint && Vector3.Distance(rear, lastFurrowPosition) < 0.9f) return;
            lastFurrowPosition = rear;
            hasFurrowPoint = true;
            if (furrowMaterial == null)
            {
                Shader shader = Shader.Find("Standard");
                if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) return;
                furrowMaterial = new Material(shader);
                furrowMaterial.color = new Color(0.19f, 0.13f, 0.075f);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 mark = rear + transform.right * (side * 0.34f);
                if (Physics.Raycast(mark + Vector3.up * 3f, Vector3.down, out RaycastHit hit, 6f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    mark.y = hit.point.y + 0.025f;
                GameObject furrow = GameObject.CreatePrimitive(PrimitiveType.Cube);
                furrow.name = "Fresh Ploughed Furrow";
                furrow.transform.position = mark;
                furrow.transform.rotation = Quaternion.LookRotation(transform.forward, Vector3.up);
                furrow.transform.localScale = new Vector3(0.12f, 0.025f, 0.92f);
                furrow.GetComponent<Renderer>().sharedMaterial = furrowMaterial;
                Collider markCollider = furrow.GetComponent<Collider>();
                if (markCollider != null) Destroy(markCollider);
                furrowSegments.Add(furrow);
            }
            while (furrowSegments.Count > 120)
            {
                GameObject oldest = furrowSegments[0];
                furrowSegments.RemoveAt(0);
                if (oldest != null) Destroy(oldest);
            }
        }

        private void BuildPlough()
        {
            Material wood=MakeMaterial(new Color(0.29f,0.19f,0.10f));
            Material iron=MakeMaterial(new Color(0.24f,0.27f,0.26f));
            AddShape(PrimitiveType.Cube,"Plough Beam",new Vector3(0f,0.85f,-1.45f),
                new Vector3(0.16f,0.16f,2.1f),wood);
            AddShape(PrimitiveType.Cube,"Plough Handle Left",new Vector3(-0.42f,1.25f,-2.1f),
                new Vector3(0.12f,0.8f,0.12f),wood);
            AddShape(PrimitiveType.Cube,"Plough Handle Right",new Vector3(0.42f,1.25f,-2.1f),
                new Vector3(0.12f,0.8f,0.12f),wood);
            GameObject blade=AddShape(PrimitiveType.Cube,"Plough Iron Share",
                new Vector3(0f,0.32f,-2.45f),new Vector3(0.85f,0.12f,0.45f),iron);
            blade.transform.localRotation=Quaternion.Euler(0f,0f,-18f);
        }

        private void BuildCar(Color color)
        {
            Material paint=MakeMaterial(color);
            Material glass=MakeMaterial(new Color(0.13f,0.20f,0.22f));
            Material rubber=MakeMaterial(new Color(0.035f,0.035f,0.032f));
            AddShape(PrimitiveType.Cube,"Car Chassis",new Vector3(0f,0.65f,0f),
                new Vector3(1.85f,0.48f,3.8f),paint);
            AddShape(PrimitiveType.Cube,"Car Cabin",new Vector3(0f,1.35f,-0.25f),
                new Vector3(1.55f,0.95f,1.85f),glass);
            AddShape(PrimitiveType.Cube,"Car Hood",new Vector3(0f,1.0f,1.15f),
                new Vector3(1.75f,0.35f,1.05f),paint);
            AddShape(PrimitiveType.Cube,"Car Roof",new Vector3(0f,1.88f,-0.25f),
                new Vector3(1.58f,0.13f,1.8f),paint);
            for(int side=-1;side<=1;side+=2)
            for(int axle=-1;axle<=1;axle+=2)
            {
                GameObject wheel=AddShape(PrimitiveType.Cylinder,"Car Wheel",
                    new Vector3(side*1.0f,0.48f,axle*1.15f),
                    new Vector3(0.32f,0.29f,0.29f),rubber);
                wheel.transform.rotation=Quaternion.Euler(0f,0f,90f);
                rotatingWheels.Add(wheel.transform);
            }
            AddShape(PrimitiveType.Cube,"Car Front Bumper",new Vector3(0f,0.45f,2.0f),
                new Vector3(1.9f,0.18f,0.15f),rubber);
            AddShape(PrimitiveType.Cube,"Car Rear Bumper",new Vector3(0f,0.45f,-2.0f),
                new Vector3(1.9f,0.18f,0.15f),rubber);
        }

        private void BuildMotorcycle(Color color)
        {
            Material paint=MakeMaterial(color);
            Material rubber=MakeMaterial(new Color(0.025f,0.025f,0.025f));
            Material metal=MakeMaterial(new Color(0.28f,0.30f,0.29f));
            AddShape(PrimitiveType.Capsule,"Motorcycle Frame",new Vector3(0f,0.78f,0f),
                new Vector3(0.35f,0.32f,1.35f),metal);
            AddShape(PrimitiveType.Sphere,"Motorcycle Tank",new Vector3(0f,1.12f,0.12f),
                new Vector3(0.65f,0.45f,0.72f),paint);
            AddShape(PrimitiveType.Cube,"Motorcycle Seat",new Vector3(0f,1.18f,-0.52f),
                new Vector3(0.48f,0.15f,0.72f),rubber);
            AddShape(PrimitiveType.Cylinder,"Motorcycle Fork",new Vector3(0f,0.83f,0.85f),
                new Vector3(0.11f,0.75f,0.11f),metal);
            for(int axle=-1;axle<=1;axle+=2)
            {
                GameObject wheel=AddShape(PrimitiveType.Cylinder,"Motorcycle Wheel",
                    new Vector3(0f,0.43f,axle*0.88f),new Vector3(0.23f,0.64f,0.64f),rubber);
                wheel.transform.rotation=Quaternion.Euler(0f,0f,90f);
                rotatingWheels.Add(wheel.transform);
            }
            AddShape(PrimitiveType.Cube,"Motorcycle Handlebar",new Vector3(0f,1.42f,0.82f),
                new Vector3(1.1f,0.09f,0.12f),metal);
            AddShape(PrimitiveType.Sphere,"Motorcycle Headlamp",new Vector3(0f,1.23f,1.02f),
                new Vector3(0.32f,0.28f,0.16f),MakeMaterial(new Color(0.88f,0.82f,0.58f)));
        }

        private GameObject AddShape(PrimitiveType type,string objectName,Vector3 localPosition,
            Vector3 scale,Material material)
        {
            GameObject part=GameObject.CreatePrimitive(type);
            part.name=objectName;
            part.transform.SetParent(transform,false);
            part.transform.localPosition=localPosition;
            part.transform.localScale=scale;
            part.GetComponent<Renderer>().sharedMaterial=material;
            Collider partCollider=part.GetComponent<Collider>();
            if(partCollider!=null) Destroy(partCollider);
            return part;
        }

        private Material MakeMaterial(Color color)
        {
            Shader shader=Shader.Find("Standard");
            if(shader==null) shader=Shader.Find("Universal Render Pipeline/Lit");
            if(shader==null) shader=Shader.Find("Unlit/Color");
            Material material=new Material(shader);
            material.color=color;
            return material;
        }

        private void AnimateWheels()
        {
            float rotation=speed*Time.deltaTime*85f;
            for(int i=0;i<rotatingWheels.Count;i++)
                if(rotatingWheels[i]!=null) rotatingWheels[i].Rotate(Vector3.up,rotation,Space.Self);
        }

        private void AnimateHorse()
        {
            if(animatedLegs.Count==0) return;
            float gait=mounted && Mathf.Abs(speed)>0.15f ? Mathf.Sin(animationClock)*24f : 0f;
            for(int i=0;i<animatedLegs.Count;i++)
            {
                if(animatedLegs[i]==null) continue;
                float phase=(i%2==0?0f:Mathf.PI);
                animatedLegs[i].localRotation=Quaternion.Euler(Mathf.Sin(animationClock+phase)*gait,0f,0f);
            }
        }

        private void OnDestroy()
        {
            if(mounted) Dismount();
            ActiveTransports.Remove(this);
        }
    }
}
