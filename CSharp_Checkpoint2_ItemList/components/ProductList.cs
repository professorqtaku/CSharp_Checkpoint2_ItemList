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
            Console.WriteLine(new string('-', 60)); // Separator line
            MessageHandler.ShowMessage($"{"Category",-20} {"Name",-25} {"Price",-10}", ConsoleColor.Green);

            foreach (var product in products)
            {
                Console.WriteLine($"{product.Category,-20} {product.Name,-25} {product.Price,-10 }");
            }
            Console.WriteLine(new string('-', 60)); // Separator line
        }
    }
}
