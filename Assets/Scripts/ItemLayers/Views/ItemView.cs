using UnityEngine;

namespace Game.ItemLayers
{
    public class ItemView : MonoBehaviour
    {
        public Collider Collider => _collider;

        [SerializeField] private GameObject _outline;
        [SerializeField] private Collider _collider;

        public void EnableOutline(bool enable)
        {
            _outline.SetActive(enable);
        }
    }
}