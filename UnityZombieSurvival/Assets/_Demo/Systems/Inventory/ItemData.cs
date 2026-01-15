using UnityEngine;

namespace Demo.Systems.Inventory
{
    [CreateAssetMenu(menuName = "Demo/ItemData")]
    public class ItemData : ScriptableObject
    {
        public string Id;
        public string DisplayName;
        public Sprite Icon;
        public int MaxStack = 1;
    }
}

