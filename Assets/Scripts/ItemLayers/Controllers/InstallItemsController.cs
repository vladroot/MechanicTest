using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.ItemLayers
{
    public class InstallItemsController : IItemInstaller
    {
        private readonly ItemLayersView _layersView;
        private readonly Transform _whiteBoard;

        private List<LayerItemData> _itemDatas;

        public InstallItemsController(ItemLayersView layersView, Transform whiteBoard)
        {
            _layersView = layersView;
            _whiteBoard = whiteBoard;
            _itemDatas = new List<LayerItemData>();
        }

        public void InstallItem(ItemView view, int layerId)
        {
            LayerItemData data = CheckItemData(view, layerId);

            data.IsFree = false;
            data.View.Collider.enabled = true;

            view.transform.parent = _layersView.transform;
            view.transform.position = data.OriginalPosition;
            view.transform.rotation = data.OriginalRotation;
        }

        public void FreeItem(ItemView view, int layerId)
        {
            LayerItemData data = CheckItemData(view, layerId);

            data.IsFree = true;

            PlaceOnWhiteBoard(view);
        }

        public bool IsLayerEmpty(int layerId)
        {
            return _itemDatas.Count(e => e.LayerId == layerId && !e.IsFree) == 0;
        }

        public bool IsLayerFull(int layerId)
        {
            return _itemDatas.Count(e => e.LayerId == layerId && !e.IsFree) == _layersView.Layers[layerId].Items.Length;
        }

        public void EnableLayer(int layerId)
        {
            foreach (var item in _itemDatas)
                item.View.Collider.enabled = item.IsFree || layerId == item.LayerId;
        }

        public bool IsItemInstalled(ItemView view)
        {
            LayerItemData data = _itemDatas.FirstOrDefault(e => e.View == view);
            return !data.IsFree;
        }

        public bool IsItemInLayer(ItemView view, int layerId)
        {
            var data = _itemDatas.FirstOrDefault(e => e.View == view);
            return data.LayerId == layerId;
        }

        private LayerItemData CheckItemData(ItemView view, int layerId)
        {
            LayerItemData data = _itemDatas.FirstOrDefault(e => e.View == view);
            if (data == null)
            {
                data = new(view, layerId, view.transform.position, view.transform.rotation);
                _itemDatas.Add(data);
            }

            return data;
        }

        // this suppose to go into separate controller, but I'm too lazy to do it now
        private void PlaceOnWhiteBoard(ItemView view)
        {
            var previousItems = _itemDatas.Where(e => e.IsFree && e.View != view);
            float freeBoardX = 0f;
            foreach (var item in previousItems)
            {
                var sphereCollider = (SphereCollider)item.View.Collider;
                float distance = sphereCollider.radius * item.View.transform.lossyScale.x * 4f;
                freeBoardX -= distance;
            }

            {
                var sphereCollider = (SphereCollider)view.Collider;
                float distance = sphereCollider.radius * view.transform.lossyScale.x * 2f;
                freeBoardX -= distance;
                view.transform.parent = _whiteBoard;
                view.transform.position = _whiteBoard.position + new Vector3(0, 0f, freeBoardX);
            }
        }
    }
}