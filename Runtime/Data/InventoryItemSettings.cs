namespace LazySloth.Inventory
{
    using Sirenix.OdinInspector;
    using UnityEngine;

    [CreateAssetMenu(fileName = "InventoryItemSettings", menuName = "_Project/Settings/InventoryItemSettings")]
    public class InventoryItemSettings : ScriptableObject
    {
        [SerializeField, Required] private string _id;
        [SerializeField, Required] private string _nameLocKey;

        [SerializeField, Required] private Sprite _icon;

        public string Id => _id;
        public string NameLocKey => _nameLocKey;
        public Sprite Icon => _icon;
    }
}