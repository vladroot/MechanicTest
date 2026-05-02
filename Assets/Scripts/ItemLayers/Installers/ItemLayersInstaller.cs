using UnityEngine;
using Zenject;

namespace Game.ItemLayers
{
    public class InputInstaller : MonoInstaller
    {
        [SerializeField] private ItemLayersView _itemLayersView;
        [SerializeField] private Transform _whiteBoard;

        public override void InstallBindings()
        {
            Container.BindInstance(_itemLayersView);
            Container.BindInterfacesTo<ItemLayersController>().AsSingle();
            Container.BindInterfacesTo<InstallItemsController>().AsSingle().WithArguments(_whiteBoard);
        }
    }
}