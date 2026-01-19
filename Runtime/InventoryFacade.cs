namespace LazySloth.Inventory
{
    public interface IInventory
    {
        void AddItem(string key, int amount);
        bool TryConsumeItem(string key, int amount);

        void ConsumeItem(string key, int amount);
        bool TryGetItem(string key, out InventoryItem item);
        int GetAmount(string key);
        bool TrySpend(Costs costs);
        bool CanAfford(Costs costs);
        bool CanAfford(Cost cost);

        bool TryConsumeCosts(Costs costs)
        {
            if (!CanAfford(costs)) { return false; }

            foreach (var cost in costs.Cost) { ConsumeItem(cost); }

            return true;
        }

        bool TryConsumeCost(Cost cost)
        {
            if (!CanAfford(cost)) { return false; }

            ConsumeItem(cost);

            return true;
        }

        void ConsumeItem(Cost cost) => ConsumeItem(cost.Key, cost.Amount);
    }

    public class InventoryFacade : IInventory
    {
        private readonly InventoryService _service;

        public InventoryFacade(InventoryService service)
        {
            _service = service;
        }

        public void AddItem(string key, int amount) => _service.AddItem(key, amount);

        public bool TryConsumeItem(string key, int amount) => _service.TryConsumeItem(key, amount);

        public void ConsumeItem(string key, int amount) => _service.ConsumeItem(key, amount);

        public bool TryGetItem(string key, out InventoryItem item) => _service.TryGetItem(key, out item);

        public int GetAmount(string key) => _service.GetAmount(key);

        public bool TrySpend(Costs costs) => _service.TrySpend(costs);

        public bool CanAfford(Costs costs) => _service.CanAfford(costs);

        public bool CanAfford(Cost cost) => _service.CanAfford(cost);
    }
}