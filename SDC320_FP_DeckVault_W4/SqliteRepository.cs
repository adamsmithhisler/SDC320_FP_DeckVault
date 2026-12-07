
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: December 6, 2026
 * Assignment: SDC320 Week 4 CP - Database Implementation
 *
 * SqliteRepository manages SQLite database connections,
 * creates the required tables, and reads and saves
 * DeckVault collection and deck information.
 *******************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;

namespace DeckVault;

// Data retrieved from the Printings, Cards, and Inventory tables.
public sealed record StoredPrinting(
    int PrintingId,
    int CardId,
    string CardName,
    string SetCode,
    string CollectorNumber,
    int OwnedQuantity);

// Data retrieved from the Decks table.
public sealed record StoredDeck(
    int DeckId,
    string DeckName,
    string CommanderName,
    string Format);

// Data retrieved from the DeckCards table.
public sealed record StoredAssignment(
    int DeckId,
    int PrintingId,
    int AssignedQuantity);

// Container for all information loaded from SQLite.
public sealed record DeckVaultSnapshot(
    List<StoredPrinting> Printings,
    List<StoredDeck> Decks,
    List<StoredAssignment> Assignments);

public sealed class SqliteRepository : IDisposable
{
    private readonly SqliteConnection _connection;

    public SqliteRepository(string databasePath = "DeckVault.db")
    {
        _connection = new SqliteConnection(
            $"Data Source={databasePath}");

        _connection.Open();

        // Enforce foreign-key relationships.
        using (SqliteCommand command = _connection.CreateCommand())
        {
            command.CommandText = "PRAGMA foreign_keys = ON;";
            command.ExecuteNonQuery();
        }

        InitializeDatabase();
    }

    // Create the five tables from the Week 2 database design.
    public void InitializeDatabase()
    {
        string[] statements =
        {
            """
            CREATE TABLE IF NOT EXISTS Cards (
                CardId INTEGER PRIMARY KEY,
                Name TEXT NOT NULL COLLATE NOCASE UNIQUE
            );
            """,

            """
            CREATE TABLE IF NOT EXISTS Printings (
                PrintingId INTEGER PRIMARY KEY,
                CardId INTEGER NOT NULL,
                SetCode TEXT NOT NULL COLLATE NOCASE,
                CollectorNumber TEXT NOT NULL COLLATE NOCASE,
                UNIQUE (CardId, SetCode, CollectorNumber),
                FOREIGN KEY (CardId) REFERENCES Cards(CardId)
            );
            """,

            """
            CREATE TABLE IF NOT EXISTS Inventory (
                PrintingId INTEGER PRIMARY KEY,
                OwnedQuantity INTEGER NOT NULL
                    CHECK (OwnedQuantity >= 0),
                FOREIGN KEY (PrintingId)
                    REFERENCES Printings(PrintingId)
                    ON DELETE CASCADE
            );
            """,

            """
            CREATE TABLE IF NOT EXISTS Decks (
                DeckId INTEGER PRIMARY KEY,
                DeckName TEXT NOT NULL,
                CommanderName TEXT NOT NULL,
                Format TEXT NOT NULL
            );
            """,

            """
            CREATE TABLE IF NOT EXISTS DeckCards (
                DeckId INTEGER NOT NULL,
                PrintingId INTEGER NOT NULL,
                AssignedQuantity INTEGER NOT NULL
                    CHECK (AssignedQuantity > 0),
                PRIMARY KEY (DeckId, PrintingId),
                FOREIGN KEY (DeckId)
                    REFERENCES Decks(DeckId)
                    ON DELETE CASCADE,
                FOREIGN KEY (PrintingId)
                    REFERENCES Printings(PrintingId)
            );
            """
        };

        foreach (string sql in statements)
        {
            using SqliteCommand command = _connection.CreateCommand();
            command.CommandText = sql;
            command.ExecuteNonQuery();
        }
    }

    // READ: Load saved cards, printings, quantities, and decks.
    public DeckVaultSnapshot ReadSnapshot()
    {
        List<StoredPrinting> printings = new();
        List<StoredDeck> decks = new();
        List<StoredAssignment> assignments = new();

        using (SqliteCommand command = _connection.CreateCommand())
        {
            command.CommandText =
                """
                SELECT p.PrintingId, p.CardId, c.Name,
                       p.SetCode, p.CollectorNumber,
                       i.OwnedQuantity
                FROM Printings p
                JOIN Cards c ON c.CardId = p.CardId
                JOIN Inventory i ON i.PrintingId = p.PrintingId
                ORDER BY p.PrintingId;
                """;

            using SqliteDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                printings.Add(new StoredPrinting(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetString(3),
                    reader.GetString(4),
                    reader.GetInt32(5)));
            }
        }

        using (SqliteCommand command = _connection.CreateCommand())
        {
            command.CommandText =
                """
                SELECT DeckId, DeckName, CommanderName, Format
                FROM Decks
                ORDER BY DeckId;
                """;

            using SqliteDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                decks.Add(new StoredDeck(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.GetString(3)));
            }
        }

        using (SqliteCommand command = _connection.CreateCommand())
        {
            command.CommandText =
                """
                SELECT DeckId, PrintingId, AssignedQuantity
                FROM DeckCards
                ORDER BY DeckId, PrintingId;
                """;

            using SqliteDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                assignments.Add(new StoredAssignment(
                    reader.GetInt32(0),
                    reader.GetInt32(1),
                    reader.GetInt32(2)));
            }
        }

        return new DeckVaultSnapshot(
            printings, decks, assignments);
    }

    // SAVE: Persist the current validated inventory state.
    public void SaveSnapshot(InventoryService inventory)
    {
        IReadOnlyList<CollectionEntry> entries =
            inventory.GetCollectionEntries();

        IReadOnlyList<Deck> decks = inventory.GetDecks();

        // Either all changes succeed or none are committed.
        using SqliteTransaction transaction =
            _connection.BeginTransaction();

        string[] deleteStatements =
        {
            "DELETE FROM DeckCards;",
            "DELETE FROM Decks;",
            "DELETE FROM Inventory;",
            "DELETE FROM Printings;",
            "DELETE FROM Cards;"
        };

        foreach (string statement in deleteStatements)
        {
            Execute(transaction, statement);
        }

        // Save each unique card identity.
        foreach (Card card in entries
            .Select(entry => entry.Printing.Card)
            .DistinctBy(card => card.CardId))
        {
            Execute(
                transaction,
                """
                INSERT INTO Cards (CardId, Name)
                VALUES (@CardId, @Name);
                """,
                ("@CardId", card.CardId),
                ("@Name", card.Name));
        }

        // Save individual printings and owned quantities.
        foreach (CollectionEntry entry in entries)
        {
            CardPrinting printing = entry.Printing;

            Execute(
                transaction,
                """
                INSERT INTO Printings
                    (PrintingId, CardId, SetCode, CollectorNumber)
                VALUES
                    (@PrintingId, @CardId, @SetCode, @Number);
                """,
                ("@PrintingId", printing.PrintingId),
                ("@CardId", printing.Card.CardId),
                ("@SetCode", printing.SetCode),
                ("@Number", printing.CollectorNumber));

            Execute(
                transaction,
                """
                INSERT INTO Inventory (PrintingId, OwnedQuantity)
                VALUES (@PrintingId, @Owned);
                """,
                ("@PrintingId", printing.PrintingId),
                ("@Owned", entry.Quantity));
        }

        // Save decks and all of their assigned card printings.
        foreach (Deck deck in decks)
        {
            Execute(
                transaction,
                """
                INSERT INTO Decks
                    (DeckId, DeckName, CommanderName, Format)
                VALUES
                    (@DeckId, @DeckName, @Commander, @Format);
                """,
                ("@DeckId", deck.DeckId),
                ("@DeckName", deck.DeckName),
                ("@Commander", deck.CommanderName),
                ("@Format", deck.Format));

            foreach (DeckAssignment assignment in deck.Assignments)
            {
                Execute(
                    transaction,
                    """
                    INSERT INTO DeckCards
                        (DeckId, PrintingId, AssignedQuantity)
                    VALUES
                        (@DeckId, @PrintingId, @Quantity);
                    """,
                    ("@DeckId", deck.DeckId),
                    ("@PrintingId", assignment.Printing.PrintingId),
                    ("@Quantity", assignment.Quantity));
            }
        }

        transaction.Commit();
    }

    // Execute parameterized SQL inside the current transaction.
    private void Execute(
        SqliteTransaction transaction,
        string sql,
        params (string Name, object Value)[] parameters)
    {
        using SqliteCommand command = _connection.CreateCommand();

        command.Transaction = transaction;
        command.CommandText = sql;

        foreach (var parameter in parameters)
        {
            command.Parameters.AddWithValue(
                parameter.Name, parameter.Value);
        }

        command.ExecuteNonQuery();
    }

    // Release the database connection.
    public void Dispose()
    {
        _connection.Dispose();
    }
}
