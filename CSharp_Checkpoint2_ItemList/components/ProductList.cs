using CSharp_Checkpoint2_ItemList.utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Checkpoint2_ItemList.components
{
    class ProductList
    {
        public List<Product> Products {  get; set; } = new List<Product>();

        public ProductList() { }

        public void AddProduct(Product product)
        {
            Products.Add(product);
            MessageHandler.ShowMessage($"Product successfully added: {product.Name} ({product.Category}) - ${product.Price}", ConsoleColor.Green);
        }

        public void ShowList()
        {
            ShowList(Products);
        }

        public void ShowList(List<Product> products)
        {
            // Print table header
            Console.WriteLine(new string('-', 60)); // Separator line
            MessageHandler.ShowMessage($"{"Category",-20} {"Name",-25} {"Price",-10}", ConsoleColor.Green);
            
            if (Products.Count == 0)
            {
                MessageHandler.ShowMessage("No products to display.", ConsoleColor.Yellow);
                return;
            }

            foreach (var product in Products)
            {
                Console.WriteLine($"{product.Category,-20} {product.Name,-25} {product.Price,-10 }");
            }
            double totalSum = getSum();
            Console.WriteLine($"{"",-20} {"Total amount:",-25} {totalSum.ToString("F2"),-10}");

            Console.WriteLine(new string('-', 60)); // Separator line
        }

        public void SearchProduct(string search)
        {


        }

        private double getSum()
        {
            double sum = 0;
            foreach (var product in Products)
            {
                sum += product.Price;
            }
            return sum;
        }
    }
}
