using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Checkpoint2_ItemList.components
{
    class ItemManager
    {
        public List<Item> items {  get; set; } = new List<Item>();

        public ItemManager() { }

        public void AddItem(Item item)
        {
            items.Add(item);
        }

    }
}
