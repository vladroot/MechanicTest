using UnityEngine;
using Zenject;

namespace Game.Camera
{
    public class CameraInstaller : MonoInstaller
    {
        [SerializeField] private CameraView _camera;
        [SerializeField] private CameraSettings _settings;

        public override void InstallBindings()
        {
            Container.BindInstance(_camera);
            Container.BindInstance(_settings);
            Container.BindInterfacesTo<CameraController>().AsSingle().WithArguments(_camera);
        }
    }
}