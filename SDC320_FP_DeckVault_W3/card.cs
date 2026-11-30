
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 Final Project - DeckVault
 *
 * Card represents an individual Magic: The Gathering card.
 * It stores the card ID and name, independently of printings.
 *******************************************************************/

using System;

namespace DeckVault;

public class Card
{
    public int CardId { get; private set; }

    public string Name { get; private set; }

    public Card(int cardId, string name)
    {
        if (cardId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cardId));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Card name cannot be empty.");
        }

        CardId = cardId;
        Name = name.Trim();
    }

    public string GetDisplayName()
    {
        return Name;
    }
}
