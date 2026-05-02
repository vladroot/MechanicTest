using UnityEngine;
using Zenject;

namespace Game.Focus
{
    [CreateAssetMenu(menuName = "Installers/Game/FocusInstaller", fileName = "FocusInstaller")]
    public class FocusInstaller : ScriptableObjectInstaller
    {
        [SerializeField] private FocusSettings _settings;

        public override void InstallBindings()
        {
            Container.BindInstance(_settings);
            Container.BindInterfacesTo<FocusController>().AsSingle();
        }
    }
}