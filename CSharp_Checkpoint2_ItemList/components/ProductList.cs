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
            MessageHandler.ShowMessage($"Product successfully added: {product.Name} ({product.Category}) - {product.Price}", ConsoleColor.Green);
        }

        public bool HasMatch(string searchTerm)
        {
            return Products.Any(product =>
                product.Name.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        public void ShowList(bool showTotal = true, string? searchName = null)
        {
            PrintHeader();

            if (!Products.Any())
            {
                MessageHandler.ShowMessage("No products to display.", ConsoleColor.Yellow);
                return;
            }

            var sortedProducts = Products.OrderBy(p => p.Price).ThenBy(p => p.Category).ToList();

            foreach (var product in sortedProducts)
            {
                string productDetail = $"{product.Category,-20} {product.Name,-25} {product.Price,-10}";

                ConsoleColor color = (searchName != null && product.Name.IndexOf(searchName, StringComparison.OrdinalIgnoreCase) >= 0)
                    ? ConsoleColor.DarkMagenta
                    : ConsoleColor.White;

                MessageHandler.ShowMessage(productDetail, color);
            }

            if (showTotal)
            {
                PrintTotalAmount();
            }
            MessageHandler.ShowMessage(new string('-', 60)); // Separator line
        }

        private void PrintHeader()
        {
            MessageHandler.ShowMessage(new string('-', 60)); // Separator line
            MessageHandler.ShowMessage($"{"Category",-20} {"Name",-25} {"Price",-10}", ConsoleColor.Green);
        }

        private void PrintTotalAmount()
        {
            double totalSum = Products.Sum(product => product.Price);
            MessageHandler.ShowMessage($"{"",-20} {"Total amount:",-25} {totalSum:F2,-10}");
        }
    }
}
