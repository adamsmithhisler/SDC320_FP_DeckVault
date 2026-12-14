
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: December 6, 2026
 * Assignment: SDC320 Week 4 CP - Database Implementation
 *
 * InventoryService manages card identities, printings,
 * owned quantities, decks, and physical card assignments.
 *
 * It validates inventory operations, implements IReportable,
 * and restores saved data from the SQLite database.
 *******************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DeckVault;

public sealed class InventoryService : IReportable
{
    private readonly Dictionary<int, Card> _cards = new();

    private readonly Dictionary<int, CardPrinting> _printings = new();

    private readonly Dictionary<int, int> _owned = new();

    private readonly Dictionary<int, Deck> _decks = new();

    private int _nextCardId = 1;
    private int _nextPrintingId = 1;
    private int _nextDeckId = 1;

    // Restore saved records into an empty inventory.
    public void LoadSnapshot(DeckVaultSnapshot snapshot)
    {
        if (snapshot == null)
        {
            throw new ArgumentNullException(nameof(snapshot));
        }

        if (_cards.Count > 0 ||
            _printings.Count > 0 ||
            _decks.Count > 0)
        {
            throw new InvalidOperationException(
                "Saved data can only be loaded into an empty inventory.");
        }

        // Restore cards, printings, and owned quantities.
        foreach (StoredPrinting stored in
                 snapshot.Printings.OrderBy(p => p.PrintingId))
        {
            if (!_cards.TryGetValue(stored.CardId, out Card? card))
            {
                card = new Card(stored.CardId, stored.CardName);
                _cards.Add(card.CardId, card);
            }

            CardPrinting printing = new CardPrinting(
                stored.PrintingId,
                card,
                stored.SetCode,
                stored.CollectorNumber);

            _printings.Add(printing.PrintingId, printing);
            _owned.Add(printing.PrintingId, stored.OwnedQuantity);

            _nextCardId = Math.Max(
                _nextCardId,
                checked(stored.CardId + 1));

            _nextPrintingId = Math.Max(
                _nextPrintingId,
                checked(stored.PrintingId + 1));
        }

        // Restore saved decks.
        foreach (StoredDeck stored in
                 snapshot.Decks.OrderBy(d => d.DeckId))
        {
            Deck deck = new Deck(
                stored.DeckId,
                stored.DeckName,
                stored.CommanderName,
                stored.Format);

            _decks.Add(deck.DeckId, deck);

            _nextDeckId = Math.Max(
                _nextDeckId,
                checked(stored.DeckId + 1));
        }

        // Restore assignments using the existing validation rules.
        foreach (StoredAssignment stored in snapshot.Assignments)
        {
            AssignToDeck(
                stored.DeckId,
                stored.PrintingId,
                stored.AssignedQuantity);
        }
    }

    // CREATE: Add a new card printing.
    public CardPrinting AddPrinting(
        string cardName,
        string setCode,
        string collectorNumber,
        int ownedQuantity)
    {
        if (string.IsNullOrWhiteSpace(cardName) ||
            string.IsNullOrWhiteSpace(setCode) ||
            string.IsNullOrWhiteSpace(collectorNumber))
        {
            throw new ArgumentException(
                "Card name, set code, and collector number are required.");
        }

        if (ownedQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ownedQuantity));
        }

        cardName = cardName.Trim();
        setCode = setCode.Trim().ToUpperInvariant();
        collectorNumber = collectorNumber.Trim();

        Card? card = _cards.Values.FirstOrDefault(
            c => c.Name.Equals(
                cardName,
                StringComparison.OrdinalIgnoreCase));

        // Prevent duplicate card printings.
        if (card != null && _printings.Values.Any(p =>
            p.Card.CardId == card.CardId &&
            p.SetCode.Equals(
                setCode,
                StringComparison.OrdinalIgnoreCase) &&
            p.CollectorNumber.Equals(
                collectorNumber,
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "This printing already exists. Update its quantity.");
        }

        if (card == null)
        {
            card = new Card(_nextCardId++, cardName);
            _cards.Add(card.CardId, card);
        }

        CardPrinting printing = new CardPrinting(
            _nextPrintingId++,
            card,
            setCode,
            collectorNumber);

        _printings.Add(printing.PrintingId, printing);
        _owned.Add(printing.PrintingId, ownedQuantity);

        return printing;
    }

    // READ: Find a printing by its ID.
    public CardPrinting GetPrinting(int printingId)
    {
        if (!_printings.TryGetValue(
            printingId, out CardPrinting? printing))
        {
            throw new KeyNotFoundException(
                $"Printing #{printingId} was not found.");
        }

        return printing;
    }

    // UPDATE: Change owned quantity without invalidating assignments.
    public void UpdateOwnedQuantity(int printingId, int newQuantity)
    {
        GetPrinting(printingId);

        if (newQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newQuantity));
        }

        int assigned = GetAssignedCopies(printingId);

        if (newQuantity < assigned)
        {
            throw new InvalidOperationException(
                $"Cannot reduce owned copies below {assigned}. " +
                "These copies are assigned to decks.");
        }

        _owned[printingId] = newQuantity;
    }

    // DELETE: Remove a printing if no copies are assigned.
    public void RemovePrinting(int printingId)
    {
        CardPrinting printing = GetPrinting(printingId);

        if (GetAssignedCopies(printingId) > 0)
        {
            throw new InvalidOperationException(
                "Unassign this printing from every deck first.");
        }

        _printings.Remove(printingId);
        _owned.Remove(printingId);

        // Remove an unused card identity.
        if (!_printings.Values.Any(
            p => p.Card.CardId == printing.Card.CardId))
        {
            _cards.Remove(printing.Card.CardId);
        }
    }

    // CREATE: Add a new deck.
    public Deck CreateDeck(
        string name,
        string commander,
        string format = "Commander")
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Deck name is required.");
        }

        if (_decks.Values.Any(d =>
            d.DeckName.Equals(
                name.Trim(),
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "A deck with that name already exists.");
        }

        Deck deck = new Deck(
            _nextDeckId,
            name,
            commander,
            format);

        _decks.Add(deck.DeckId, deck);
        _nextDeckId++;

        return deck;
    }

    // READ: Retrieve a deck by ID.
    public Deck GetDeck(int deckId)
    {
        if (!_decks.TryGetValue(deckId, out Deck? deck))
        {
            throw new KeyNotFoundException(
                $"Deck #{deckId} was not found.");
        }

        return deck;
    }

    // READ: Return all decks in alphabetical order.
    public IReadOnlyList<Deck> GetDecks()
    {
        return _decks.Values
            .OrderBy(d => d.DeckName)
            .ToList();
    }

    // UPDATE: Change a deck's name, commander, and format.
    public void UpdateDeck(
        int deckId,
        string name,
        string commander,
        string format)
    {
        Deck deck = GetDeck(deckId);

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Deck name is required.");
        }

        if (_decks.Values.Any(d =>
            d.DeckId != deckId &&
            d.DeckName.Equals(
                name.Trim(),
                StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                "Another deck already uses that name.");
        }

        deck.UpdateDetails(name, commander, format);
    }

    // DELETE: Remove a deck and release its assignments.
    public void DeleteDeck(int deckId)
    {
        GetDeck(deckId);
        _decks.Remove(deckId);
    }

    // Calculate copies assigned to all decks.
    public int GetAssignedCopies(int printingId)
    {
        GetPrinting(printingId);

        return _decks.Values.Sum(deck =>
            deck.Assignments
                .Where(a => a.Printing.PrintingId == printingId)
                .Sum(a => a.Quantity));
    }

    // Calculate copies remaining in inventory.
    public int GetAvailableCopies(int printingId)
    {
        GetPrinting(printingId);

        return _owned[printingId] - GetAssignedCopies(printingId);
    }

    // Assign available physical copies to a deck.
    public void AssignToDeck(int deckId, int printingId, int quantity)
    {
        Deck deck = GetDeck(deckId);
        CardPrinting printing = GetPrinting(printingId);

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Assignment quantity must be positive.");
        }

        int available = GetAvailableCopies(printingId);

        if (quantity > available)
        {
            throw new InvalidOperationException(
                $"Only {available} copies are available. " +
                $"Cannot assign {quantity}.");
        }

        DeckAssignment assignment = new DeckAssignment(
            deckId,
            printing,
            quantity);

        deck.AddAssignment(assignment);
    }

    // Release assigned copies from a deck.
    public void UnassignFromDeck(
        int deckId,
        int printingId,
        int quantity)
    {
        Deck deck = GetDeck(deckId);
        GetPrinting(printingId);

        deck.RemoveAssignment(printingId, quantity);
    }

    // Create a collection view with calculated quantities.
    public IReadOnlyList<CollectionEntry> GetCollectionEntries()
    {
        return _printings.Values
            .OrderBy(p => p.Card.Name)
            .ThenBy(p => p.SetCode)
            .ThenBy(p => p.CollectorNumber)
            .Select(p => new CollectionEntry(
                p,
                _owned[p.PrintingId],
                GetAssignedCopies(p.PrintingId)))
            .ToList();
    }

    // Search cards by name, set code, or collector number.
    public IReadOnlyList<CollectionEntry> SearchCards(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return GetCollectionEntries();
        }

        return GetCollectionEntries()
            .Where(entry =>
                entry.Printing.Card.Name.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase) ||
                entry.Printing.SetCode.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase) ||
                entry.Printing.CollectorNumber.Contains(
                    searchTerm,
                    StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Demonstrate polymorphism through CardEntry.
    public IReadOnlyList<CardEntry> GetEntriesForPrinting(int printingId)
    {
        CardPrinting printing = GetPrinting(printingId);

        List<CardEntry> entries = new()
        {
            new CollectionEntry(
                printing,
                _owned[printingId],
                GetAssignedCopies(printingId))
        };

        foreach (Deck deck in _decks.Values)
        {
            foreach (DeckAssignment assignment in deck.Assignments)
            {
                if (assignment.Printing.PrintingId == printingId)
                {
                    entries.Add(assignment);
                }
            }
        }

        return entries;
    }

    // Display the decks using a specific card printing.
    private string GetDeckUsage(int printingId)
    {
        string[] usage = _decks.Values
            .SelectMany(deck => deck.Assignments
                .Where(a => a.Printing.PrintingId == printingId)
                .Select(a => $"{deck.DeckName} ({a.Quantity})"))
            .ToArray();

        return usage.Length == 0
            ? "None"
            : string.Join(", ", usage);
    }

    // Generate a report for the entire collection.
    public string GenerateReport()
    {
        StringBuilder report = new StringBuilder();

        report.AppendLine("DECKVAULT - COLLECTION REPORT");
        report.AppendLine("DeckVault v1.0 - SQLite Inventory");

        report.AppendLine(
            "ID | Card | Set | Print # | Owned | " +
            "Assigned | Available | Deck Using It");

        report.AppendLine(new string('-', 85));

        IReadOnlyList<CollectionEntry> entries =
            GetCollectionEntries();

        if (entries.Count == 0)
        {
            report.AppendLine(
                "Collection is empty. Add a printing to begin.");
        }

        foreach (CollectionEntry entry in entries)
        {
            CardPrinting printing = entry.Printing;

            report.AppendLine(
                $"{printing.PrintingId} | " +
                $"{printing.Card.Name} | " +
                $"{printing.SetCode} | " +
                $"{printing.CollectorNumber} | " +
                $"{entry.Quantity} | " +
                $"{entry.AssignedQuantity} | " +
                $"{entry.AvailableQuantity} | " +
                $"{GetDeckUsage(printing.PrintingId)}");
        }

        return report.ToString();
    }
}

