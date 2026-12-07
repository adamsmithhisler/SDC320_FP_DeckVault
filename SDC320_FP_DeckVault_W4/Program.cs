
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: December 6, 2026
 * Assignment: SDC320 Week 4 CP - Database Implementation
 *
 * Main console application for DeckVault.
 *
 * Provides collection management, searching, inventory updates,
 * deck management, physical card assignments, and reports.
 *
 * Week 4 integrates persistent storage using SQLite.
 *******************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;

namespace DeckVault;

public static class Program
{
    private static readonly InventoryService Inventory = new();

    private static SqliteRepository? Database;

    public static void Main(string[] args)
    {
        // Open SQLite and restore saved information.
        using SqliteRepository database =
            new SqliteRepository("DeckVault.db");

        Database = database;

        DeckVaultSnapshot savedData = database.ReadSnapshot();

        Inventory.LoadSnapshot(savedData);

        Console.WriteLine(
            "Adam Smithhisler - SDC320 Week 4 Database Implementation");

        Console.WriteLine("DECKVAULT: MTG Collection Manager");
        Console.WriteLine("SQLite storage: DeckVault.db");

        Console.WriteLine(
            $"Loaded {Inventory.GetCollectionEntries().Count} printings " +
            $"and {Inventory.GetDecks().Count} decks from the database.\n");

        // Load sample data only when requested and the database is empty.
        if (args.Any(arg => arg.Equals(
            "--demo",
            StringComparison.OrdinalIgnoreCase)))
        {
            if (Inventory.GetCollectionEntries().Count == 0 &&
                Inventory.GetDecks().Count == 0)
            {
                LoadDemonstrationData();
                SaveChanges();
            }
            else
            {
                Console.WriteLine(
                    "Saved data exists; demo records were not duplicated.\n");
            }
        }

        bool running = true;

        while (running)
        {
            ShowMenu();

            int selection = ReadNumber(
                "Select an option: ", 1);

            try
            {
                switch (selection)
                {
                    case 1:
                        DisplayCollection();
                        break;

                    case 2:
                        SearchCards();
                        break;

                    case 3:
                        AddPrinting();
                        break;

                    case 4:
                        UpdateInventory();
                        break;

                    case 5:
                        RemovePrinting();
                        break;

                    case 6:
                        ManageDecks();
                        break;

                    case 7:
                        AssignCard();
                        break;

                    case 8:
                        UnassignCard();
                        break;

                    case 9:
                        DisplayReport();
                        break;

                    case 10:
                        running = false;
                        break;

                    default:
                        Console.WriteLine(
                            "Choose a menu option from 1 through 10.");
                        break;
                }
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is InvalidOperationException ||
                ex is KeyNotFoundException ||
                ex is OverflowException)
            {
                Console.WriteLine(
                    $"Operation rejected: {ex.Message}");
            }

            Console.WriteLine();
        }

        Console.WriteLine(
            "Exiting DeckVault. Successful changes are saved to SQLite.");
    }

    // Display the main application menu.
    private static void ShowMenu()
    {
        Console.WriteLine("========== DECKVAULT ==========");
        Console.WriteLine("1. View Card Collection");
        Console.WriteLine("2. Search for a Card");
        Console.WriteLine("3. Add a Card or Printing");
        Console.WriteLine("4. Update Inventory Quantity");
        Console.WriteLine("5. Remove a Card Printing");
        Console.WriteLine("6. View and Manage Decks");
        Console.WriteLine("7. Assign Cards to a Deck");
        Console.WriteLine("8. Unassign Cards from a Deck");
        Console.WriteLine("9. Generate Inventory Report");
        Console.WriteLine("10. Exit");
    }

    // Display the collection and printing details.
    private static void DisplayCollection()
    {
        Console.WriteLine(Inventory.GenerateReport());

        Console.Write(
            "Enter a printing ID for details " +
            "(or press Enter to return): ");

        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            return;
        }

        if (!int.TryParse(input, out int printingId) ||
            printingId <= 0)
        {
            Console.WriteLine("Invalid printing ID.");
            return;
        }

        Console.WriteLine(
            "\nPrinting information and deck assignments:");

        // CardEntry demonstrates polymorphism.
        foreach (CardEntry entry in
                 Inventory.GetEntriesForPrinting(printingId))
        {
            Console.WriteLine(entry.Describe());
        }
    }

    // Search existing printings by card, set, or collector number.
    private static void SearchCards()
    {
        Console.Write(
            "Search by card name, set code, or collector number: ");

        string term = Console.ReadLine() ?? string.Empty;

        IReadOnlyList<CollectionEntry> matches =
            Inventory.SearchCards(term);

        if (matches.Count == 0)
        {
            Console.WriteLine("No matching printings found.");
            return;
        }

        foreach (CollectionEntry entry in matches)
        {
            Console.WriteLine(
                $"#{entry.Printing.PrintingId}: " +
                entry.Describe());
        }
    }

    // CREATE: Add a card printing and save it.
    private static void AddPrinting()
    {
        string name = ReadRequired("Card name: ");
        string set = ReadRequired("Set code: ");

        string number = ReadRequired(
            "Collector number (preserve leading zeros): ");

        int owned = ReadNumber("Copies owned: ", 0);

        CardPrinting printing = Inventory.AddPrinting(
            name, set, number, owned);

        SaveChanges();

        Console.WriteLine(
            $"Added printing #{printing.PrintingId}: " +
            $"{printing.GetDisplayLabel()} " +
            $"({owned} owned).");
    }

    // UPDATE: Change inventory quantity and save.
    private static void UpdateInventory()
    {
        DisplayBriefCollection();

        int printingId = ReadNumber(
            "Printing ID to update: ", 1);

        int newOwned = ReadNumber(
            "New total owned quantity: ", 0);

        Inventory.UpdateOwnedQuantity(
            printingId, newOwned);

        SaveChanges();

        Console.WriteLine(
            "Inventory updated. Available copies: " +
            Inventory.GetAvailableCopies(printingId));
    }

    // DELETE: Remove an unused printing and save.
    private static void RemovePrinting()
    {
        DisplayBriefCollection();

        int printingId = ReadNumber(
            "Printing ID to remove: ", 1);

        CardPrinting printing =
            Inventory.GetPrinting(printingId);

        if (!Confirm(
            $"Delete {printing.GetDisplayLabel()}? (y/n): "))
        {
            return;
        }

        Inventory.RemovePrinting(printingId);

        SaveChanges();

        Console.WriteLine("Printing removed.");
    }

    // Display the deck management submenu.
    private static void ManageDecks()
    {
        Console.WriteLine(
            "\n---------- DECK MANAGEMENT ----------");

        Console.WriteLine("1. List decks");
        Console.WriteLine("2. Create deck");
        Console.WriteLine("3. View a deck report");
        Console.WriteLine("4. Update a deck");
        Console.WriteLine("5. Delete a deck");
        Console.WriteLine("0. Return to main menu");

        int selection = ReadNumber("Choose: ", 0);

        switch (selection)
        {
            case 0:
                break;

            case 1:
                ShowDeckList();
                break;

            case 2:
            {
                string name = ReadRequired("Deck name: ");

                string commander = ReadRequired(
                    "Commander name: ");

                string format = ReadRequired(
                    "Format (e.g., Commander): ");

                Deck deck = Inventory.CreateDeck(
                    name, commander, format);

                SaveChanges();

                Console.WriteLine(
                    $"Created deck #{deck.DeckId}: " +
                    deck.DeckName);

                break;
            }

            case 3:
            {
                ShowDeckList();

                int deckId = ReadNumber(
                    "Deck ID to view: ", 1);

                Console.WriteLine(
                    Inventory.GetDeck(deckId).GenerateReport());

                break;
            }

            case 4:
            {
                ShowDeckList();

                int deckId = ReadNumber(
                    "Deck ID to update: ", 1);

                string name = ReadRequired("New deck name: ");

                string commander = ReadRequired(
                    "New commander: ");

                string format = ReadRequired("New format: ");

                Inventory.UpdateDeck(
                    deckId, name, commander, format);

                SaveChanges();

                Console.WriteLine("Deck updated.");

                break;
            }

            case 5:
            {
                ShowDeckList();

                int deckId = ReadNumber(
                    "Deck ID to delete: ", 1);

                Deck deck = Inventory.GetDeck(deckId);

                if (Confirm(
                    $"Delete {deck.DeckName} and " +
                    "release its cards? (y/n): "))
                {
                    Inventory.DeleteDeck(deckId);

                    SaveChanges();

                    Console.WriteLine(
                        "Deck deleted. Assigned copies released.");
                }

                break;
            }

            default:
                Console.WriteLine(
                    "Choose an option from 0 through 5.");
                break;
        }
    }

    // Assign physical copies to a deck.
    private static void AssignCard()
    {
        ShowDeckList();

        int deckId = ReadNumber("Deck ID: ", 1);

        DisplayBriefCollection();

        int printingId = ReadNumber("Printing ID: ", 1);

        int copies = ReadNumber(
            "Copies to assign: ", 1);

        Inventory.AssignToDeck(
            deckId, printingId, copies);

        SaveChanges();

        Console.WriteLine(
            $"Assigned {copies} copies. " +
            "Remaining available: " +
            Inventory.GetAvailableCopies(printingId));
    }

    // Remove assigned physical copies from a deck.
    private static void UnassignCard()
    {
        ShowDeckList();

        int deckId = ReadNumber("Deck ID: ", 1);

        Console.WriteLine(
            Inventory.GetDeck(deckId).GenerateReport());

        DisplayBriefCollection();

        int printingId = ReadNumber(
            "Printing ID to unassign: ", 1);

        int copies = ReadNumber(
            "Copies to unassign: ", 1);

        Inventory.UnassignFromDeck(
            deckId, printingId, copies);

        SaveChanges();

        Console.WriteLine(
            $"Released {copies} copies. " +
            "Available: " +
            Inventory.GetAvailableCopies(printingId));
    }

    // Display collection and deck reports.
    private static void DisplayReport()
    {
        IReportable collectionReport = Inventory;

        Console.WriteLine(
            collectionReport.GenerateReport());

        foreach (Deck deck in Inventory.GetDecks())
        {
            IReportable deckReport = deck;

            Console.WriteLine(
                deckReport.GenerateReport());
        }
    }

    // Display a shorter list of physical card printings.
    private static void DisplayBriefCollection()
    {
        Console.WriteLine("Available printings:");

        foreach (CollectionEntry entry in
                 Inventory.GetCollectionEntries())
        {
            Console.WriteLine(
                $"#{entry.Printing.PrintingId}: " +
                $"{entry.Printing.GetDisplayLabel()} | " +
                $"Owned: {entry.Quantity} | " +
                $"Available: {entry.AvailableQuantity}");
        }
    }

    // Display all existing decks.
    private static void ShowDeckList()
    {
        IReadOnlyList<Deck> decks =
            Inventory.GetDecks();

        if (decks.Count == 0)
        {
            Console.WriteLine("No decks created yet.");
        }

        foreach (Deck deck in decks)
        {
            Console.WriteLine(
                $"#{deck.DeckId}: {deck.DeckName} " +
                $"({deck.CommanderName})");
        }
    }

    // Read a nonempty string.
    private static string ReadRequired(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            string input =
                (Console.ReadLine() ?? string.Empty).Trim();

            if (!string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            Console.WriteLine("This field is required.");
        }
    }

    // Read an integer that meets a minimum value.
    private static int ReadNumber(string prompt, int minimum)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(
                Console.ReadLine(),
                out int number) &&
                number >= minimum)
            {
                return number;
            }

            Console.WriteLine(
                "Enter a whole number greater than " +
                $"or equal to {minimum}.");
        }
    }

    // Confirm a potentially destructive operation.
    private static bool Confirm(string prompt)
    {
        Console.Write(prompt);

        string answer =
            (Console.ReadLine() ?? string.Empty).Trim();

        return answer.Equals(
                   "y",
                   StringComparison.OrdinalIgnoreCase) ||
               answer.Equals(
                   "yes",
                   StringComparison.OrdinalIgnoreCase);
    }

    // Save the collection and deck data to SQLite.
    private static void SaveChanges()
    {
        if (Database == null)
        {
            throw new InvalidOperationException(
                "The SQLite database has not been initialized.");
        }

        Database.SaveSnapshot(Inventory);
    }

    // Create sample data when the database is empty.
    private static void LoadDemonstrationData()
    {
        CardPrinting printing = Inventory.AddPrinting(
            "Sample Card Alpha",
            "TST",
            "001",
            3);

        Inventory.AddPrinting(
            "Sample Card Beta",
            "TST",
            "002",
            1);

        Deck deck = Inventory.CreateDeck(
            "Demo Commander Deck",
            "Sample Commander");

        Inventory.AssignToDeck(
            deck.DeckId,
            printing.PrintingId,
            2);

        Console.WriteLine(
            "Demo data loaded: 3 owned, " +
            "2 assigned, 1 available.\n");
    }
}
