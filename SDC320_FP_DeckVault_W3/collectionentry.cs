
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 Final Project - DeckVault
 *
 * CollectionEntry inherits from CardEntry.
 * It tracks owned, assigned, and available quantities
 * for a particular card printing.
 *******************************************************************/

using System;

namespace DeckVault;

public sealed class CollectionEntry : CardEntry
{
    public int AssignedQuantity { get; private set; }

    public int AvailableQuantity
    {
        get
        {
            return Quantity - AssignedQuantity;
        }
    }

    public CollectionEntry(
        CardPrinting printing,
        int ownedQuantity,
        int assignedQuantity)
        : base(printing, ownedQuantity)
    {
        if (assignedQuantity < 0 ||
            assignedQuantity > ownedQuantity)
        {
            throw new ArgumentOutOfRangeException(
                nameof(assignedQuantity),
                "Assigned quantity cannot exceed owned quantity.");
        }

        AssignedQuantity = assignedQuantity;
    }

    public override string Describe()
    {
        return $"COLLECTION: {Printing.GetDisplayLabel()} | " +
               $"Owned: {Quantity} | " +
               $"Assigned: {AssignedQuantity} | " +
               $"Available: {AvailableQuantity}";
    }
}
