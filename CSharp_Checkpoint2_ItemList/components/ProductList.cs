using CSharp_Checkpoint2_ItemList.utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Checkpoint2_ItemList.components
{
    class ProductList
    {
        public List<Product> products {  get; set; } = new List<Product>();

        public ProductList() { }

        public void AddItem(Product item)
        {
            products.Add(item);
            MessageHandler.ShowMessage($"Item successfully added: {item.Name} ({item.Category}) - ${item.Price}", ConsoleColor.Green);
        }

        public void ShowAllItems()
        {
            // Print table header
            Console.WriteLine($"{"Category",-20} {"Name",-25} {"Price",-10}");
            //Console.WriteLine(new string('-', 60)); // Separator line

            // Print each item
            foreach (var product in products)
            {
                Console.WriteLine($"{item.Category,-20} {item.Name,-25} {item.Price,-10 }");
            }
        }
    }
}
