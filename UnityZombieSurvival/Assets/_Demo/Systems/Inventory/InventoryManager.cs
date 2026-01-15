using System.Collections.Generic;
using UnityEngine;

namespace Demo.Systems.Inventory
{
    public class InventoryManager : MonoBehaviour
    {
        public int Capacity = 20;
        readonly List<ItemData> items = new List<ItemData>();

        public bool Add(ItemData item)
        {
            if (item == null) return false;
            if (items.Count >= Capacity) return false;
            items.Add(item);
            return true;
        }

        public bool Remove(ItemData item)
        {
            if (item == null) return false;
            return items.Remove(item);
        }

        public IReadOnlyList<ItemData> Items => items;
    }
}

