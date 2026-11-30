
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 Final Project - DeckVault
 *
 * DeckAssignment inherits from CardEntry.
 * It represents copies of a printing assigned to a deck.
 *******************************************************************/

using System;

namespace DeckVault;

public sealed class DeckAssignment : CardEntry
{
    public int DeckId { get; private set; }

    public DeckAssignment(
        int deckId,
        CardPrinting printing,
        int quantity)
        : base(printing, quantity)
    {
        if (deckId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(deckId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Assignment quantity must be positive.");
        }

        DeckId = deckId;
    }

    // Allows controlled updates from within the application.
    internal void SetQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity));
        }

        Quantity = quantity;
    }

    public override string Describe()
    {
        return $"DECK #{DeckId}: " +
               $"{Printing.GetDisplayLabel()} | " +
               $"Assigned: {Quantity}";
    }
}
