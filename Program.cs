using System;
using System.Collections.Generic;
using System.Linq;

namespace LoopsLab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string choice;
            do
            {
                Console.WriteLine("\n=== Guild Console ===");
                Console.WriteLine("1) Count-to-N (while)");
                Console.WriteLine("2) Game Menu (do/while)");
                Console.WriteLine("3) Guild Roster (for + List)");
                Console.WriteLine("4) Exit");
                Console.Write("Pick: ");
                choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1": CountToN(); break;
                    case "2": GameMenu(); break;
                    case "3": GuildRoster(); break;
                    case "4": Console.WriteLine("Goodbye!"); break;
                    default: Console.WriteLine("Unknown option."); break;
                }
            } while (choice != "4");
        }

        static void CountToN()
        {
            Console.Write("Pick a number, any number: ");

            string? input = Console.ReadLine();
            int target;
            while (!int.TryParse(input, out target) || target < 1)
            {
                Console.Write("Try again (whole number >= 1): ");
                input = Console.ReadLine();
            }

            int counter = 0;
            while (counter < target)
            {
                counter++;
                Console.WriteLine($"The Count is: {counter}");
            }
            Console.WriteLine("Loop has completed.");
        }

        static void GameMenu()
        {
            string choice;
            do
            {
                Console.WriteLine("\n--- Main Menu ---");
                Console.WriteLine("1. Start New Game");
                Console.WriteLine("2. Load Game");
                Console.WriteLine("3. Options");
                Console.WriteLine("4. Exit");
                Console.Write("Enter your choice: ");
                choice = (Console.ReadLine() ?? "").Trim();

                switch (choice)
                {
                    case "1": Console.WriteLine("Starting new game..."); break;
                    case "2": Console.WriteLine("Loading saved game (pretend)..."); break;
                    case "3": Console.WriteLine("Options coming soon."); break;
                    case "4": Console.WriteLine("Thanks for playing!"); break;
                    default: Console.WriteLine("Unknown option."); break;
                }
            } while (choice != "4");
        }

        static void GuildRoster()
        {
            var characterNames = new List<string>
            {
                "Aragon", "Jim", "Thunderous Monk", "Legos", "Gemini", "Fred"
            };

            Console.WriteLine($"\nThere are {characterNames.Count} characters in Thunderous Pajama Pants Guild.");
            Console.WriteLine($"The first character is: {characterNames[0]}");
            Console.WriteLine($"The third character is: {characterNames[2]}");

            for (int i = 0; i < 2; i++)
            {
                Console.Write("Add a new character name: ");
                string? name = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(name))
                    characterNames.Add(name.Trim());
            }

            Console.WriteLine("\nCharacter Roster Below");
            for (int i = 0; i < characterNames.Count; i++)
            {
                Console.WriteLine($"Guild Member #{i + 1}: {characterNames[i]}");
            }

            Console.Write("\nSearch for a member (or press Enter to skip): ");
            string? query = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(query))
            {
                int idx = characterNames.FindIndex(c =>
                    c.Equals(query.Trim(), StringComparison.OrdinalIgnoreCase));
                Console.WriteLine(idx >= 0
                    ? $"Found '{query}' at position #{idx + 1}."
                    : $"'{query}' not found.");
            }
        }
    }
}
