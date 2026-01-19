namespace LazySloth.Inventory
{
    using Logger;
    using Storage;

    public class InventoryService
    {
        private readonly IStorage _storage;
        private readonly ILogger _logger;

        public InventoryService(
            IStorage storage,
            ILogger logger
        )
        {
            _storage = storage;
            _logger = logger;
        }

        public void AddItem(string key, int amount)
        {
            if (TryGetItem(key, out var item)) { item.Add(amount); }
            else { item = new InventoryItem(key, amount); }

            _storage.SaveData(key, item);
        }

        public bool TryConsumeItem(string key, int amount)
        {
            if (TryGetItem(key, out var item))
            {
                ConsumeItem(key, amount);
                return true;
            }

            return false;
        }

        public void ConsumeItem(string key, int amount)
        {
            if (TryGetItem(key, out var item))
            {
                item.Subtract(amount);
                _storage.SaveData(key, item);
            }
            else { _logger.LogWarning($"Cannot consume item {key} because it doesn't exist"); }
        }

        public bool TryGetItem(string key, out InventoryItem item) => _storage.TryGetData(key, out item);

        public int GetAmount(string key) => TryGetItem(key, out var item) ? item.Amount : 0;

        public bool TrySpend(Costs costs)
        {
            if (!CanAfford(costs)) { return false; }

            foreach (var cost in costs.Cost) { ConsumeItem(cost.Key, cost.Amount); }

            return true;
        }

        public bool CanAfford(Costs costs)
        {
            foreach (var cost in costs.Cost)
            {
                if (!CanAfford(cost)) { return false; }
            }

            return true;
        }

        public bool CanAfford(Cost cost) => TryGetItem(cost.Key, out var item) && item.Amount >= cost.Amount;
    }
}