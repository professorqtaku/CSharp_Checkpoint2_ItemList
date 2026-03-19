using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Checkpoint2_ItemList.components
{
    class ItemList
    {
        public List<Item> items {  get; set; } = new List<Item>();

        public ItemList() { }

        public void AddItem(Item item)
        {
            items.Add(item);
        }

        public void ShowAllItems()
        {
            // Print table header
            Console.WriteLine($"{"Category",-20} {"Name",-25} {"Price",-10}");
            //Console.WriteLine(new string('-', 60)); // Separator line

            // Print each item
            foreach (var item in items)
            {
                Console.WriteLine($"{item.Category,-20} {item.Name,-25} {item.Price,-10 }");
            }
        }
    }
}
