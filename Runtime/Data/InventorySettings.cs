namespace LazySloth.Inventory
{
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    [CreateAssetMenu(fileName = "InventorySettings", menuName = "_Project/Settings/InventorySettings")]
    public class InventorySettings : ScriptableObject
    {
        [Button]
        private void AddItem(string key = "sc", int amount = 100)
        {
            if (!TryGetInventory(out var inventory)) { return; }

            inventory.AddItem(key, amount);
        }

        [Button]
        private void ConsumeItem(string key = "sc", int amount = 10)
        {
            if (!TryGetInventory(out var inventory)) { return; }

            inventory.ConsumeItem(key, amount);
        }

        private bool TryGetInventory(out InventoryFacade inventory)
        {
            if (!ProjectContext.HasInstance)
            {
                Debug.LogWarning("No project context instance found");
                inventory = null;
                return false;
            }

            inventory = ProjectContext.Instance.Container.TryResolve<InventoryFacade>();
            if (inventory != null) { return true; }

            Debug.LogWarning("Failed to resolve for InventoryFacade");
            return false;
        }
    }
}