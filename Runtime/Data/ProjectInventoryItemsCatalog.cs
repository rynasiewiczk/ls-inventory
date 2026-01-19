namespace LazySloth.Inventory
{
    using System.Collections.Generic;
    using System.Linq;
    using Cysharp.Threading.Tasks;
    using Sirenix.OdinInspector;
    using UnityEngine;

    [CreateAssetMenu(fileName = "InventoryCatalog", menuName = "_Project/Catalogs/Inventory")]
    public class ProjectInventoryItemsCatalog : ScriptableObject
    {
        [SerializeField, Required] private List<InventoryItemSettings> _items;

        public UniTask<bool> TryGetItem(string id, out InventoryItemSettings item)
        {
            item = _items.FirstOrDefault(i => i.Id == id);
            return UniTask.FromResult(item != null);
        }
    }
}