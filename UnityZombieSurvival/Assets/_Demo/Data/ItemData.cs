using UnityEngine;

namespace Demo.Data
{
    [CreateAssetMenu(menuName = "Demo/ItemDataAsset")]
    public class ItemDataAsset : ScriptableObject
    {
        public Demo.Systems.Inventory.ItemData Item;
    }
}

