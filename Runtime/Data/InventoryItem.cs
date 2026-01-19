namespace LazySloth.Inventory
{
    using System;
    using Storage;
    using Sirenix.OdinInspector;
    using UnityEngine;

    [Serializable]
    public class InventoryItem : ISaveData
    {
        [SerializeField, Required] private string _key;
        [SerializeField, Required] private int _amount;

        public string Key => _key;
        public int Amount => _amount;

        public InventoryItem(string key, int amount)
        {
            _key = key;
            _amount = amount;
        }

        public void Add(int amount) => Change(amount);

        public void Subtract(int amount) => Change(-amount);

        private void Change(int amount)
        {
            _amount += amount;
            _amount = Mathf.Max(_amount, 0);
        }
    }
}