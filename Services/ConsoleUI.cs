
using System;

namespace FINALS_PROJECT_OOP.Services
{
    // Shared screen layout and messages, so every menu looks the same.
    public static class ConsoleUI
    {
        private const int Width = 50;

        // Clear the screen and show the MealMate heading
        public static void ShowHeader(string title)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine(new string('=', Width));
            Console.WriteLine("                 MEALMATE");
            Console.WriteLine("       CAMPUS FOOD ORDERING SYSTEM");
            Console.WriteLine(new string('-', Width));
            Console.WriteLine("  " + title.ToUpper());
            Console.WriteLine(new string('=', Width));

            Console.ResetColor();
            Console.WriteLine();
        }

        // Show a smaller heading without clearing the screen
        public static void ShowSection(string title)
        {
            Console.WriteLine();
            Console.WriteLine(title.ToUpper());
            ShowLine();
        }

        // Show a separator line
        public static void ShowLine()
        {
            Console.WriteLine(new string('-', Width));
        }

        // Display success messages in green
        public static void ShowSuccess(string message)
        {
            ShowMessage("[SUCCESS] " + message, ConsoleColor.Green);
        }

        // Display warning messages in yellow
        public static void ShowWarning(string message)
        {
            ShowMessage("[WARNING] " + message, ConsoleColor.Yellow);
        }

        // Display error messages in red
        public static void ShowError(string message)
        {
            ShowMessage("[ERROR] " + message, ConsoleColor.Red);
        }

        // Display a message using the specified color
        private static void ShowMessage(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        // Ask a Yes/No question until the user answers Y or N
        public static bool Confirm(string question)
        {
            while (true)
            {
                Console.Write("\n" + question + " (Y/N): ");

                string input = Console.ReadLine();

                // No more input is treated as No
                if (input == null)
                {
                    return false;
                }

                string answer = input.Trim().ToUpper();

                if (answer == "Y")
                {
                    return true;
                }

                if (answer == "N")
                {
                    return false;
                }

                ShowError("Please type Y for Yes or N for No.");
            }
        }

        // Ask for a number until the input is valid. 0 means go back.
        public static int ReadNumber(string prompt)
        {
            while (true)
            {
                Console.Write("\n" + prompt + " (0 to go back): ");

                string input = Console.ReadLine();

                if (input == null)
                {
                    return 0;
                }

                int number;

                if (int.TryParse(input.Trim(), out number) && number >= 0)
                {
                    return number;
                }

                ShowError("Please enter a whole number, such as 1.");
            }
        }

        // Ask for required text. Returns null if the user types C to cancel.
        public static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write("\n" + prompt + ": ");

                string input = Console.ReadLine();

                if (input == null || input.Trim().ToUpper() == "C")
                {
                    return null;
                }

                input = input.Trim();

                if (input == "")
                {
                    ShowError("This field cannot be empty.");
                }
                else if (input.Contains("|"))
                {
                    ShowError("The | character is not allowed.");
                }
                else
                {
                    return input;
                }
            }
        }

        // Read a password and show * instead of the characters
        public static string ReadPassword(string prompt)
        {
            Console.Write(prompt);

            // Hiding is not possible when input comes from a file
            if (Console.IsInputRedirected)
            {
                return Console.ReadLine() ?? "";
            }

            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        // Turn a saved status into readable words
        public static string FormatStatus(string status)
        {
            if (status == "ReadyForPickup")
            {
                return "Ready for Pickup";
            }

            if (status == "ForVerification")
            {
                return "For Verification";
            }

            return status;
        }

        // Wait so the user can read the screen
        public static void Pause()
        {
            Console.Write("\nPress Enter to continue...");
            Console.ReadLine();
        }
    }
}
