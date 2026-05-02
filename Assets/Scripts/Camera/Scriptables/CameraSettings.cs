using UnityEngine;

namespace Game.Camera
{
    [CreateAssetMenu(menuName = "ScriptableObject/Game/CameraSettings", fileName = "CameraSettings")]
    public class CameraSettings : ScriptableObject
    {
        public float HorizontalSpeed => _horizontalSpeed;
        public float VerticalSpeed => _verticalSpeed;
        public float MaxDistance => _maxDistance;

        [SerializeField] private float _horizontalSpeed;
        [SerializeField] private float _verticalSpeed;
        [SerializeField] private float _maxDistance;
    }
}