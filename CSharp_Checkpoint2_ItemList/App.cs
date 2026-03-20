using CSharp_Checkpoint2_ItemList.components;
using CSharp_Checkpoint2_ItemList.utils;
using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Checkpoint2_ItemList
{
    class App
    {
        private ProductList products = new ProductList();
        public void Run()
        {
           ShowMenu();
        }

        private void ShowMenu()
        {
            while (true)
            {
                Console.WriteLine(new string('-', 60)); // Separator line
                MessageHandler.ShowMessage("To enter a new product - folow the steps | To quit - enter : \"Q\"", ConsoleColor.DarkYellow);
                string category = GetInput("Category");
                string name = GetInput("Product Name");
                double price = GetInputAndParse("Price");
                products.AddProduct(new Product(category, name, price));
            }
        }

        private double GetInputAndParse (string field)
        {
            while (true) {
                string input = GetInput(field: "Price");
                bool isSuccess = double.TryParse(input, out double parsedValue);
                if (!isSuccess)
                {
                    MessageHandler.ShowError($"Invalid input for {field}. Please enter a valid number.");
                    continue;
                }
                return parsedValue;
            }
        }

        private string GetInput(string field = "", string message = "", ConsoleColor color = ConsoleColor.White, Action? onQuit = null)
        {
            while(true)
            {
                if (!string.IsNullOrEmpty(message))
                {
                    MessageHandler.ShowMessage(message, color);
                } else if (!string.IsNullOrEmpty(field))
                {
                    MessageHandler.ShowMessage($"Enter a {field}: ", color);
                }
                string input = Console.ReadLine()?.Trim() ?? string.Empty;

                if (string.IsNullOrEmpty(input))
                {
                    MessageHandler.ShowError($"Cannot be empty or whitespace only. Please try again.");
                    continue;
                } else if (input.ToUpper() == "Q")
                {
                    if (onQuit != null)
                    {
                        onQuit();
                    }
                    else
                    {
                        BeforeQuit();
                    }
                    return ""; // This line will never be reached, but it's required to satisfy the return type.
                }

                return input;
            }
        }

        private void BeforeQuit()
        {
            products.ShowList();
            ShowSecondaryMenu();
        }
        private void Quit()
        {
            MessageHandler.ShowMessage("Thank you for using the product manager. Goodbye!", ConsoleColor.Green);
            Environment.Exit(0);
        }

        private void ShowSecondaryMenu()
        {
            MessageHandler.ShowMessage("To enter a new product - enter : \"P\" | To search for a product - enter : \"S\" | To quit - enter : \"Q\"", ConsoleColor.Blue);
            while (true)
            {
                string input = GetInput(onQuit: Quit).ToUpper();
                switch (input)
                {
                    case "P":
                        ShowMenu();
                        return;
                    case "S":
                        SearchMenu();
                        return;
                    case "Q":
                        Quit();
                        return;
                    default:
                        MessageHandler.ShowError("Invalid option. Please try again.");
                        break;
                }
            }
        }


        private void SearchMenu()
        {
            string searchTerm = GetInput(message: "Enter a search term to find products by name:");


            bool hasMatch = products.HasMatch(searchTerm);
            if (!hasMatch)
            {
                MessageHandler.ShowMessage("No products found matching the search term.", ConsoleColor.Yellow);
            }
            else
            {
                products.ShowList(searchName: searchTerm, showTotal: false);
            }
            ShowSecondaryMenu();
        }
    }
}
