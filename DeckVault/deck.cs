
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 Final Project - DeckVault
 *
 * Deck represents a constructed MTG deck.
 * It demonstrates composition by containing physical card
 * assignments and implements the IReportable interface.
 *******************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DeckVault;

public sealed class Deck : IReportable
{
    private readonly List<DeckAssignment> _assignments = new();

    public int DeckId { get; private set; }

    public string DeckName { get; private set; } = string.Empty;

    public string CommanderName { get; private set; } = string.Empty;

    public string Format { get; private set; } = string.Empty;

    public IReadOnlyList<DeckAssignment> Assignments
    {
        get { return _assignments.AsReadOnly(); }
    }

    public Deck(
        int deckId,
        string deckName,
        string commanderName,
        string format)
    {
        if (deckId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(deckId));
        }

        DeckId = deckId;

        UpdateDetails(deckName, commanderName, format);
    }

    // Updates deck information after validation.
    internal void UpdateDetails(
        string deckName,
        string commanderName,
        string format)
    {
        if (string.IsNullOrWhiteSpace(deckName) ||
            string.IsNullOrWhiteSpace(commanderName) ||
            string.IsNullOrWhiteSpace(format))
        {
            throw new ArgumentException(
                "Deck name, commander, and format are required.");
        }

        DeckName = deckName.Trim();
        CommanderName = commanderName.Trim();
        Format = format.Trim();
    }

    // Called after InventoryService validates availability.
    internal void AddAssignment(DeckAssignment assignment)
    {
        if (assignment == null)
        {
            throw new ArgumentNullException(nameof(assignment));
        }

        if (assignment.DeckId != DeckId)
        {
            throw new ArgumentException(
                "Assignment belongs to a different deck.");
        }

        DeckAssignment? existing = _assignments.FirstOrDefault(
            item => item.Printing.PrintingId ==
                    assignment.Printing.PrintingId);

        if (existing == null)
        {
            _assignments.Add(assignment);
        }
        else
        {
            existing.SetQuantity(
                checked(existing.Quantity + assignment.Quantity));
        }
    }

    // Removes or reduces the assigned quantity of a printing.
    internal void RemoveAssignment(
        int printingId,
        int quantity)
    {
        DeckAssignment? existing = _assignments.FirstOrDefault(
            item => item.Printing.PrintingId == printingId);

        if (existing == null ||
            quantity <= 0 ||
            quantity > existing.Quantity)
        {
            throw new InvalidOperationException(
                "That many copies are not assigned to this deck.");
        }

        if (quantity == existing.Quantity)
        {
            _assignments.Remove(existing);
        }
        else
        {
            existing.SetQuantity(existing.Quantity - quantity);
        }
    }

    // Creates a formatted report of cards assigned to this deck.
    public string GenerateReport()
    {
        StringBuilder report = new StringBuilder();

        report.AppendLine($"Deck #{DeckId}: {DeckName}");
        report.AppendLine(
            $"Commander: {CommanderName} | Format: {Format}");

        report.AppendLine("Card | Set | Print # | Assigned");
        report.AppendLine(new string('-', 63));

        if (_assignments.Count == 0)
        {
            report.AppendLine("No physical cards assigned yet.");
        }

        foreach (DeckAssignment item in
                 _assignments.OrderBy(x => x.Printing.Card.Name))
        {
            report.AppendLine(
                $"{item.Printing.Card.Name} | " +
                $"{item.Printing.SetCode} | " +
                $"{item.Printing.CollectorNumber} | " +
                $"{item.Quantity}");
        }

        report.AppendLine(
            $"Total assigned copies: " +
            $"{_assignments.Sum(x => x.Quantity)}");

        return report.ToString();
    }
}
