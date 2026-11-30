
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 Final Project - DeckVault
 *
 * Main console application for DeckVault.
 *
 * Provides menu-driven collection management, card searching,
 * inventory updates, deck creation, card assignment, and reports.
 *
 * Week 3 uses temporary in-memory storage.
 * SQLite integration will be implemented in Week 4.
 *******************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;

namespace DeckVault;

public static class Program
{
    private static readonly InventoryService Inventory = new();

    public static void Main(string[] args)
    {
        Console.WriteLine(
            "Adam Smithhisler - SDC320 Week 3 Class Implementation");

        Console.WriteLine("DECKVAULT: MTG Collection Manager");
        Console.WriteLine(
            "Week 3 - Inventory is stored in memory only.\n");

        // Optional sample data for testing application behavior.
        if (args.Any(arg => arg.Equals(
            "--demo",
            StringComparison.OrdinalIgnoreCase)))
        {
            LoadDemonstrationData();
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
            "Exiting DeckVault. Week 3 data was not saved.");
    }

    // Displays the main application menu.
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

    // Displays the collection and printing-specific details.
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

        // CardEntry references demonstrate polymorphism.
        foreach (CardEntry entry in
                 Inventory.GetEntriesForPrinting(printingId))
        {
            Console.WriteLine(entry.Describe());
        }
    }

    // Searches existing printing records.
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

    // Creates a new printing with owned inventory.
    private static void AddPrinting()
    {
        string name = ReadRequired("Card name: ");

        string set = ReadRequired("Set code: ");

        string number = ReadRequired(
            "Collector number (preserve leading zeros): ");

        int owned = ReadNumber("Copies owned: ", 0);

        CardPrinting printing = Inventory.AddPrinting(
            name, set, number, owned);

        Console.WriteLine(
            $"Added printing #{printing.PrintingId}: " +
            $"{printing.GetDisplayLabel()} " +
            $"({owned} owned).");
    }

    // Changes the total number of copies physically owned.
    private static void UpdateInventory()
    {
        DisplayBriefCollection();

        int printingId = ReadNumber(
            "Printing ID to update: ", 1);

        int newOwned = ReadNumber(
            "New total owned quantity: ", 0);

        Inventory.UpdateOwnedQuantity(
            printingId, newOwned);

        Console.WriteLine(
            "Inventory updated. Available copies: " +
            Inventory.GetAvailableCopies(printingId));
    }

    // Removes an unused card printing.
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

        Console.WriteLine("Printing removed.");
    }

    // Provides the deck management submenu.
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
                    name,
                    commander,
                    format);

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
                string commander = ReadRequired("New commander: ");
                string format = ReadRequired("New format: ");

                Inventory.UpdateDeck(
                    deckId,
                    name,
                    commander,
                    format);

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

    // Assigns physical card copies to a selected deck.
    private static void AssignCard()
    {
        ShowDeckList();

        int deckId = ReadNumber("Deck ID: ", 1);

        DisplayBriefCollection();

        int printingId = ReadNumber("Printing ID: ", 1);

        int copies = ReadNumber(
            "Copies to assign: ", 1);

        Inventory.AssignToDeck(
            deckId,
            printingId,
            copies);

        Console.WriteLine(
            $"Assigned {copies} copies. " +
            $"Remaining available: " +
            Inventory.GetAvailableCopies(printingId));
    }

    // Removes physical card assignments from a deck.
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
            deckId,
            printingId,
            copies);

        Console.WriteLine(
            $"Released {copies} copies. " +
            $"Available: " +
            Inventory.GetAvailableCopies(printingId));
    }

    // Displays collection and deck reports through IReportable.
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

    // Displays a shortened inventory listing.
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

    // Displays the existing decks.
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

    // Reads required text input from the user.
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

            Console.WriteLine(
                "This field is required.");
        }
    }

    // Reads an integer that meets the minimum requirement.
    private static int ReadNumber(
        string prompt,
        int minimum)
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
                $"Enter a whole number greater than " +
                $"or equal to {minimum}.");
        }
    }

    // Requests confirmation before deleting records.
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

    // Creates temporary sample data for program testing.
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
