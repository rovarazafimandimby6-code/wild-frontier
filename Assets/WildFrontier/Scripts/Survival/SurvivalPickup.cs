using UnityEngine;

namespace WildFrontier.Survival
{
    [RequireComponent(typeof(SphereCollider))]
    public sealed class SurvivalPickup : MonoBehaviour
    {
        [SerializeField] private string pickupId;
        [SerializeField] private SurvivalInventory.Item item;
        [SerializeField, Min(1)] private int amount = 1;
        [SerializeField] private string displayName = "Provisions";
        private string SaveKey => "WildFrontier.V1.Survival.Pickup." + pickupId.Trim();
        private bool hasPersistentId => !string.IsNullOrWhiteSpace(pickupId);

        public void Configure(string id, string title, SurvivalInventory.Item pickupItem, int quantity)
        {
            pickupId = string.IsNullOrWhiteSpace(id) ? string.Empty : id.Trim();
            displayName = string.IsNullOrWhiteSpace(title) ? "Provisions" : title.Trim();
            item = pickupItem;
            amount = Mathf.Clamp(quantity, 1, 99);
            SphereCollider trigger = GetComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 1.4f;
        }

        private void Start()
        {
            amount = Mathf.Clamp(amount, 1, 99);
            if (hasPersistentId && PlayerPrefs.GetInt(SaveKey, 0) == 1)
                gameObject.SetActive(false);
        }

        private void OnTriggerEnter(Collider other)
        {
            SurvivalInventory inventory = other.GetComponent<SurvivalInventory>();
            if (inventory == null) inventory = other.GetComponentInParent<SurvivalInventory>();
            if (inventory == null) return;

            if (inventory.TryAdd(item, amount, out string message))
            {
                if (hasPersistentId)
                {
                    PlayerPrefs.SetInt(SaveKey, 1);
                    PlayerPrefs.Save();
                }
                Debug.Log(displayName + " : " + message);
                gameObject.SetActive(false);
            }
            else
            {
                Debug.Log(displayName + " : " + message);
            }
        }
    }
}