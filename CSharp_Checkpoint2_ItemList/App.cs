using CSharp_Checkpoint2_ItemList.components;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Checkpoint2_ItemList
{
    class App
    {
        private ItemManager itemManager = new ItemManager();
        public void Run()
        {
           ShowMenu();
        }

        private void ShowMenu()
        {
            Console.WriteLine("To enter a new product - folow the steps | To quit - enter : \"Q\"");
            string category = GetInput("Category");
            string name = GetInput("Product Name");
            bool parseSuccess = false;
            do
            {
                string price = GetInput("Price");
                parseSuccess = double.TryParse(price, out double priceValue);
                if (parseSuccess)
                {
                    Item item = new Item(category, name, priceValue);
                    itemManager.AddItem(item);
                    Console.WriteLine("Product added successfully!");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid price. Please enter a valid number.");
                }
            } while (!parseSuccess);
        }

        private string GetInput(string field)
        {
            Console.Write($"Enter a {field}: ");
            return (Console.ReadLine() ?? string.Empty).Trim();
        }


    }
}
