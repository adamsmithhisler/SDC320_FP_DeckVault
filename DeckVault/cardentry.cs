
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 Final Project - DeckVault
 *
 * CardEntry is the abstract base class for inventory and
 * deck assignment records. It provides shared printing
 * and quantity properties.
 *******************************************************************/

using System;

namespace DeckVault;

public abstract class CardEntry
{
    public CardPrinting Printing { get; protected set; }

    public int Quantity { get; protected set; }

    protected CardEntry(
        CardPrinting printing,
        int quantity)
    {
        Printing = printing ??
            throw new ArgumentNullException(nameof(printing));

        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity cannot be negative.");
        }

        Quantity = quantity;
    }

    public abstract string Describe();
}
