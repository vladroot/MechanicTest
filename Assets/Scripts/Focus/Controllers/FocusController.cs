using System;
using Game.Camera;
using UnityEngine;
using Zenject;

namespace Game.Focus
{
    public class FocusController : IFocus, ILateTickable, IDisposable
    {
        public event Action<Collider> OnFocusChange;

        public Collider Current { get; private set; }

        private readonly ICamera _camera;
        private readonly FocusSettings _settings;
        private RaycastHit[] _castResults;

        public FocusController(ICamera camera, FocusSettings settings)
        {
            _camera = camera;
            _settings = settings;
            _castResults = new RaycastHit[1];
        }

        public void Dispose()
        {
            OnFocusChange = null;
        }

        public void LateTick()
        {
            Transform transform = _camera.CurrentCamera.transform;
            if (Physics.RaycastNonAlloc(
                transform.position, transform.forward, _castResults, _settings.MaxDistance) == 0)
            {
                Current = null;
                OnFocusChange?.Invoke(null);
                return;
            }

            Collider collider = _castResults[0].collider;
            if (collider == Current)
                return;

            Current = collider;
            OnFocusChange?.Invoke(collider);
        }

    }
}