namespace LazySloth.Inventory
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Sirenix.OdinInspector;
    using UnityEngine;

    [Serializable]
    public class Costs
    {
        [SerializeField, Required] private List<Cost> _cost;

        public IReadOnlyList<Cost> Cost => _cost;

        public Costs(List<Cost> costs)
        {
            _cost = costs;
        }

        public bool DoesMeetCosts(Costs reference)
        {
            foreach (var cost in reference.Cost)
            {
                if (!TryGetEntry(cost.Key, out var requirement)) { return false; }

                if (requirement.Amount > cost.Amount) { return false; }
            }

            return true;
        }

        public bool TryGetEntry(string key, out Cost result)
        {
            if (Cost.Any(c => c.Key == key))
            {
                result = Cost.First(c => c.Key == key);
                return true;
            }

            result = null;
            return false;
        }
    }

    [Serializable]
    public class Cost
    {
        [SerializeField, Required] private string _key = "";
        [SerializeField, Required] private int _amount;

        public string Key => _key;
        public int Amount => _amount;

        public Cost(string key, int amount)
        {
            _key = key;
            _amount = amount;
        }
    }
}