namespace Game.ItemLayers
{
    public interface IItemInstaller
    {
        void InstallItem(ItemView view, int layerId);
        void FreeItem(ItemView view, int layerId);
        bool IsLayerEmpty(int layerId);
        void EnableLayer(int layerId);
        bool IsItemInstalled(ItemView view);
        bool IsItemInLayer(ItemView view, int layerId);
        bool IsLayerFull(int layerId);
    }
}