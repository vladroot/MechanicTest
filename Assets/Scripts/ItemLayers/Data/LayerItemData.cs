using UnityEngine;

namespace Game.ItemLayers
{
    public class LayerItemData
    {
        public ItemView View => _view;
        public int LayerId => _layerId;
        public Vector3 OriginalPosition => _originalPosition;
        public Quaternion OriginalRotation => _originalRotation;

        public bool IsFree { get; set; }

        private readonly ItemView _view;
        private readonly int _layerId;
        private readonly Vector3 _originalPosition;
        private readonly Quaternion _originalRotation;

        public LayerItemData(ItemView view, int layerId, Vector3 originalPosition, Quaternion originalRotation)
        {
            _view = view;
            _layerId = layerId;
            _originalPosition = originalPosition;
            _originalRotation = originalRotation;
        }
    }
}