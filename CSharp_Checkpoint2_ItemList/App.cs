using CSharp_Checkpoint2_ItemList.components;
using CSharp_Checkpoint2_ItemList.utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Checkpoint2_ItemList
{
    class App
    {
        private ItemList itemList = new ItemList();
        public void Run()
        {
           ShowMenu();
        }

        private void ShowMenu()
        {
            Console.WriteLine("To enter a new product - folow the steps | To quit - enter : \"Q\"");
            string category = GetInput("Category");
            string name = GetInput("Product Name");
            double price = GetInputAndParse("Price");

            itemList.AddItem(new Item(category, name, price));
            itemList.ShowAllItems();
        }

        private double GetInputAndParse (string field)
        {
            while (true) {
                string input = GetInput("Price");
                bool isSuccess = double.TryParse(input, out double parsedValue);
                if (!isSuccess)
                {
                    MessageHandler.ShowError($"Invalid input for {field}. Please enter a valid number.");
                    continue;
                }
                return parsedValue;
            }
        }

        private string GetInput(string field)
        {
            string input = "";
            do
            {
                Console.Write($"Enter a {field}: ");
                input = Console.ReadLine()?.Trim() ?? string.Empty;
                if (string.IsNullOrEmpty(input))
                {
                    MessageHandler.ShowError($"Cannot be empty or whitespace only. Please try again.");
                }
            } while (string.IsNullOrEmpty(input));


            return input; // Return as string if parsing is not required
        }


    }
}
