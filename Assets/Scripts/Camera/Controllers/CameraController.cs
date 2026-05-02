using Common.Input;
using UnityEngine;
using Zenject;

namespace Game.Camera
{
    public class CameraController : IInitializable, ITickable, ICamera
    {
        public UnityEngine.Camera CurrentCamera => _view.Camera;

        private readonly CameraView _view;
        private readonly CameraSettings _cameraSettings;
        private readonly IPlayerInput _playerInput;

        public CameraController(CameraView cameraView, CameraSettings cameraSettings, IPlayerInput playerInput)
        {
            _view = cameraView;
            _cameraSettings = cameraSettings;
            _playerInput = playerInput;
        }

        public void Initialize()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void Tick()
        {
            Vector2 lookValue = _playerInput.MouseMoveValue;
            _view.Body.localEulerAngles += Vector3.up * lookValue.x * _cameraSettings.HorizontalSpeed * Time.deltaTime;
            _view.Head.localEulerAngles -= Vector3.right * lookValue.y * _cameraSettings.VerticalSpeed * Time.deltaTime;
        }
    }
}