
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 Final Project - DeckVault
 *
 * CardPrinting stores printing-specific information,
 * including its associated card, set code, and print number.
 *******************************************************************/

using System;

namespace DeckVault;

public class CardPrinting
{
    public int PrintingId { get; private set; }

    public Card Card { get; private set; }

    public string SetCode { get; private set; }

    public string CollectorNumber { get; private set; }

    public CardPrinting(
        int printingId,
        Card card,
        string setCode,
        string collectorNumber)
    {
        if (printingId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(printingId));
        }

        Card = card ??
            throw new ArgumentNullException(nameof(card));

        if (string.IsNullOrWhiteSpace(setCode) ||
            string.IsNullOrWhiteSpace(collectorNumber))
        {
            throw new ArgumentException(
                "Set code and collector number are required.");
        }

        PrintingId = printingId;
        SetCode = setCode.Trim().ToUpperInvariant();
        CollectorNumber = collectorNumber.Trim();
    }

    public string GetDisplayLabel()
    {
        return $"{Card.Name} [{SetCode} #{CollectorNumber}]";
    }
}
