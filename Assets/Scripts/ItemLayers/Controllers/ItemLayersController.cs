using System;
using System.Linq;
using Common.Input;
using Game.Focus;
using UnityEngine;
using Zenject;

namespace Game.ItemLayers
{
    public class ItemLayersController : IDisposable, IInitializable
    {
        private readonly IItemInstaller _itemInstaller;
        private readonly ItemLayersView _layersView;
        private readonly IPlayerInput _playerInput;
        private readonly IFocus _focus;

        private int _currentLayerId;
        private ItemView _focusItem;

        public ItemLayersController(
            IItemInstaller itemInstaller,
            ItemLayersView layersView,
            IPlayerInput playerInput,
            IFocus focus)
        {
            _itemInstaller = itemInstaller;
            _layersView = layersView;
            _playerInput = playerInput;
            _focus = focus;
        }

        public void Initialize()
        {
            _playerInput.OnMouseDown += ProcessClick;
            _focus.OnFocusChange += UpdateOutline;
            _currentLayerId = 0;
            for (int i = 0; i < _layersView.Layers.Length; i++)
            {
                var items = _layersView.Layers[i].Items;
                foreach (var itemView in items)
                {
                    _itemInstaller.InstallItem(itemView, i);
                    itemView.EnableOutline(false);
                    itemView.Collider.enabled = i == _currentLayerId;
                }
            }
        }

        public void Dispose()
        {
            _playerInput.OnMouseDown -= ProcessClick;
            _focus.OnFocusChange -= UpdateOutline;
        }

        private void UpdateOutline(Collider collider)
        {
            if (_focusItem != null)
                _focusItem.EnableOutline(false);

            foreach (var layer in _layersView.Layers)
            {
                var itemView = layer.Items.FirstOrDefault(e => e.Collider == collider);
                if (itemView != null)
                {
                    _focusItem = itemView;
                    _focusItem.EnableOutline(true);
                    break;
                }
            }
        }

        private void ProcessClick(Vector2 position)
        {
            if (_focusItem == null)
                return;

            _focusItem.EnableOutline(false);

            if (_itemInstaller.IsItemInstalled(_focusItem))
                ProcessInstalledItems();
            else
                ProcessFreeItems();
        }

        private void ProcessInstalledItems()
        {
            if (_itemInstaller.IsItemInLayer(_focusItem, _currentLayerId))
                _itemInstaller.FreeItem(_focusItem, _currentLayerId);

            if (!_itemInstaller.IsLayerEmpty(_currentLayerId) || _currentLayerId >= _layersView.Layers.Length - 1)
                return;

            _currentLayerId++;
            if (_currentLayerId >= _layersView.Layers.Length)
                return;
            _itemInstaller.EnableLayer(_currentLayerId);
        }

        private void ProcessFreeItems()
        {
            if (_itemInstaller.IsLayerFull(_currentLayerId) && _currentLayerId > 0)
            {
                _currentLayerId--;
                _itemInstaller.EnableLayer(_currentLayerId);
            }

            if (_itemInstaller.IsItemInLayer(_focusItem, _currentLayerId))
                _itemInstaller.InstallItem(_focusItem, _currentLayerId);

        }
    }
}