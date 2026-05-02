using UnityEngine;

namespace Game.ItemLayers
{
    public class ItemLayersView : MonoBehaviour
    {
        public LayerItemViewData[] Layers => _layers;

        [SerializeField] private LayerItemViewData[] _layers;
    }
}