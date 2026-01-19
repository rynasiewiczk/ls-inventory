namespace LazySloth.Inventory
{
    using System;
    using Sirenix.OdinInspector;
    using UnityEngine;
    using Zenject;

    [Serializable]
    public class InventoryInstaller
    {
        [SerializeField, Required] private InventorySettings _settings;

        public void Install(DiContainer container)
        {
            container.Bind<InventoryFacade>().AsSingle().NonLazy();
            container.BindInstance(_settings).AsSingle();

            container.Bind<InventoryService>().AsSingle().NonLazy();
        }
    }
}