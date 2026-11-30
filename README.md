# DeckVault — MTG Collection Manager

**Student:** Adam Smithhisler  
**Course:** SDC320 — Advanced Object-Oriented Programming Using C#  
**Assignment:** Week 3 — Class Implementation  
**Project:** SDC320_FP_DeckVault_W3  
**Institution:** ECPI University

## Project Overview

DeckVault is a C# console application designed to manage a physical Magic: The Gathering card collection and track which cards are assigned to individual decks.

The application distinguishes between different printings of the same card using set codes and collector numbers. It also tracks owned, assigned, and available quantities to prevent users from assigning more physical copies than they own.

## Week 3 Implementation

This phase focuses on implementing the application's object-oriented class structure and functionality.

The application currently supports:

- Adding, searching, updating, and removing card printings.
- Tracking owned, assigned, and available quantities.
- Creating, updating, viewing, and deleting decks.
- Assigning and unassigning physical cards to decks.
- Preventing duplicate printings and invalid inventory operations.
- Generating collection and deck reports through an interactive console.

## Object-Oriented Programming Concepts

**Abstraction:** The abstract `CardEntry` class defines shared properties and behavior for collection entries and deck assignments.

**Inheritance:** `CollectionEntry` and `DeckAssignment` inherit from `CardEntry`.

**Polymorphism:** Derived classes provide different implementations of `Describe()`. Reporting classes also implement the shared `IReportable` interface.

**Composition:** The `Deck` class contains a collection of `DeckAssignment` objects, while `CardPrinting` references a `Card`.

**Encapsulation:** Private and protected setters restrict direct modification of important application data.

**Constructors:** Classes use constructors to initialize objects and validate required information.

## Project Files

| File | Purpose |
|---|---|
| Program.cs | Console menu and user interaction |
| Card.cs | Card identity |
| CardPrinting.cs | Set and collector-number information |
| CardEntry.cs | Abstract base class |
| CollectionEntry.cs | Physical inventory quantities |
| DeckAssignment.cs | Physical card allocations |
| Deck.cs | Deck management and reporting |
| IReportable.cs | Reporting interface |
| InventoryService.cs | Business logic and inventory validation |

## Running the Application

Requires the .NET 10 SDK.

Open a terminal in the project directory and run:

```powershell
dotnet build
dotnet run
```

To launch with sample inventory and deck data:

```powershell
dotnet run -- --demo
```

## Example Inventory

| Card | Set | Print # | Owned | Assigned | Available |
|---|---|---|---:|---:|---:|
| Sample Card Alpha | TST | 001 | 3 | 2 | 1 |
| Sample Card Beta | TST | 002 | 1 | 0 | 1 |

These are demonstration records, not actual collection data.

## Testing

The Week 3 application has been manually tested for successful compilation, card searches, inventory calculations, card assignments, over-allocation prevention, deck management, duplicate printing detection, and deletion protection.

## Current Limitations

Week 3 stores collection information in memory. Records are not retained after closing the application.

SQLite database integration and persistent storage are scheduled for Week 4.

## Project Development

- **Week 1:** Project proposal
- **Week 2:** Application and database design
- **Week 3:** Class implementation and functional testing
- **Week 4:** SQLite database implementation
- **Week 5:** Final project documentation and submission

---

**Author:** Adam Smithhisler  
**Project:** DeckVault  
**Development Language:** C#
