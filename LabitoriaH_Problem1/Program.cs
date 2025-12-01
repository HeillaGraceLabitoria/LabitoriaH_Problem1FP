using System;
using System.Collections.Generic;

namespace LabitoriaH_Problem1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Dictionary<string, string> Movies = new Dictionary<string, string>();
            Dictionary<string, string> Roles = new Dictionary<string, string>();
            Dictionary<string, string> Quotes = new Dictionary<string, string>();

            string[] validRoles = { "Protagonist", "Antagonist", "Sidekick", "Supporting" };

            Console.WriteLine("Welcome to Disney Movie Character Tracking System");

            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine(" 1 - Add Character");
                Console.WriteLine(" 2 - Edit Character");
                Console.WriteLine(" 3 - Remove Character");
                Console.WriteLine(" 4 - Search Character");
                Console.WriteLine(" 5 - Display All Characters");
                Console.WriteLine(" 6 - Exit");
                Console.Write("Choose an action: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Character Name: ");
                        string name = Console.ReadLine();

                        if (string.IsNullOrEmpty(name))
                        {
                            Console.WriteLine("Character name cannot be empty!");
                            break;
                        }

                        if (Movies.ContainsKey(name))
                        {
                            Console.WriteLine("Character already exists!");
                            break;
                        }

                        Console.Write("Enter Movie Title: ");
                        string movie = Console.ReadLine();
                        if (string.IsNullOrEmpty(movie))
                        {
                            Console.WriteLine("Movie title cannot be empty!");
                            break;
                        }

                        Console.Write("Enter Role (Protagonist, Antagonist, Sidekick, Supporting): ");
                        string role = Console.ReadLine();
                        if (Array.IndexOf(validRoles, role) == -1)
                        {
                            Console.WriteLine("Invalid role entered!");
                            break;
                        }
                        Console.Write("Enter Signature Quote: ");
                        string quote = Console.ReadLine();
                        if (string.IsNullOrEmpty(quote))
                        {
                            Console.WriteLine("Quote cannot be empty!");
                            break;
                        }
                        Movies[name] = movie;
                        Roles[name] = role;
                        Quotes[name] = quote;

                        Console.WriteLine($"{name} added successfully!");
                        break;
       
                    case "2":
                        Console.Write("Enter Character Name to Edit: ");
                        string editName = Console.ReadLine();

                        if (!Movies.ContainsKey(editName))
                        {
                            Console.WriteLine("Character not found!");
                            break;
                        }

                        Console.WriteLine("Leave field blank to keep current value.");

                        Console.Write($"New Movie Title (Current: {Movies[editName]}): ");
                        string newMovie = Console.ReadLine();
                        if (!string.IsNullOrEmpty(newMovie))
                            Movies[editName] = newMovie;

                        Console.Write($"New Role (Current: {Roles[editName]}): ");
                        string newRole = Console.ReadLine();
                        if (!string.IsNullOrEmpty(newRole))
                        {
                            if (Array.IndexOf(validRoles, newRole) == -1)
                            {
                                Console.WriteLine("Invalid role! Edit cancelled.");
                                break;
                            }
                            Roles[editName] = newRole;
                        }
                        Console.Write($"New Quote (Current: {Quotes[editName]}): ");
                        string newQuote = Console.ReadLine();
                        if (!string.IsNullOrEmpty(newQuote))
                            Quotes[editName] = newQuote;

                        Console.WriteLine("Character updated successfully!");
                        break;

                    case "3":
                        Console.Write("Enter Character Name to Remove: ");
                        string removeName = Console.ReadLine();

                        if (!Movies.ContainsKey(removeName))
                        {
                            Console.WriteLine("Character not found!");
                            break;
                        }

                        Console.Write($"Are you sure you want to delete {removeName}? (Y/N): ");
                        string confirm = Console.ReadLine().ToUpper();

                        if (confirm == "Y")
                        {
                            Movies.Remove(removeName);
                            Roles.Remove(removeName);
                            Quotes.Remove(removeName);
                            Console.WriteLine($"{removeName} removed successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Operation cancelled.");
                        }
                        break;

                    case "4":
                        Console.Write("Enter Character Name to Search: ");
                        string searchName = Console.ReadLine();

                        if (!Movies.ContainsKey(searchName))
                        {
                            Console.WriteLine("Character not found!");
                            break;
                        }

                        Console.WriteLine("\n=== CHARACTER FOUND ===");
                        Console.WriteLine($"Name:   {searchName}");
                        Console.WriteLine($"Movie:  {Movies[searchName]}");
                        Console.WriteLine($"Role:   {Roles[searchName]}");
                        Console.WriteLine($"Quote:  {Quotes[searchName]}");
                        break;


                    case "5":
                        if (Movies.Count == 0)
                        {
                            Console.WriteLine("No characters in the system!");
                            break;
                        }

                        Console.WriteLine("\n=== ALL DISNEY CHARACTERS ===");
                        foreach (var key in Movies.Keys)
                        {
                            Console.WriteLine("--------------------------------------");
                            Console.WriteLine($"Name:   {key}");
                            Console.WriteLine($"Movie:  {Movies[key]}");
                            Console.WriteLine($"Role:   {Roles[key]}");
                            Console.WriteLine($"Quote:  {Quotes[key]}");
                        }
                        break;

         
                    case "6":
                        Console.Write("Are you sure you want to exit? (Y/N): ");
                        string exitChoice = Console.ReadLine().ToUpper();

                        if (exitChoice == "Y")
                        {
                            Console.WriteLine("Exiting program... Goodbye!");
                            return;
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid option! Try again.");
                        break;
                }
            }
        }
    }
}
