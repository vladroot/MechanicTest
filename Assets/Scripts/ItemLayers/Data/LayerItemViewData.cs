using UnityEngine;

namespace Game.ItemLayers
{
    [System.Serializable]
    public class LayerItemViewData
    {
        public ItemView[] Items => _items;

        [SerializeField] private ItemView[] _items;
    }
}