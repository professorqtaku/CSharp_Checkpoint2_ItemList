using System;
using System.Collections.Generic;
using System.Text;

namespace CSharp_Checkpoint2_ItemList.utils
{
    public static class MessageHandler
    {
        public static void ShowMessage(string message, ConsoleColor? color = null)
        {
            if (color != null)
            {
                Console.ForegroundColor = color.Value;
            }
            Console.WriteLine(message);
            if (color != null)
            {
                Console.ResetColor();
            }
        }

        public static void ShowError(string message)
        {
            ShowMessage(message, ConsoleColor.Red);
        }
    }
}

