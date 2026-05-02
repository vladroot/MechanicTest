using UnityEngine;

namespace Game.Camera
{
    public class CameraView : MonoBehaviour
    {
        public UnityEngine.Camera Camera => _camera;
        public Transform Body => _body;
        public Transform Head => _head;

        [SerializeField] private UnityEngine.Camera _camera;
        [SerializeField] private Transform _body;
        [SerializeField] private Transform _head;
    }
}