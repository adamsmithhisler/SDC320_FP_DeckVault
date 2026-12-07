# DeckVault — MTG Collection Manager

**Student:** Adam Smithhisler  
**Course:** SDC320 — Advanced Object-Oriented Programming Using C#  
**Institution:** ECPI University  
**Project:** SDC320_FP_DeckVault  
**Current Assignment:** Week 4 — Database Implementation  
**Development Language:** C#  
**Framework:** .NET 10  
**Database:** SQLite

## Project Overview

DeckVault is a C# console application designed to manage a physical Magic: The Gathering card collection and track which cards are assigned to individual decks.

The application distinguishes between different printings of the same card using set codes and collector numbers. It tracks owned, assigned, and available quantities to prevent users from assigning more physical copies than they own.

DeckVault began as an object-oriented application using in-memory collections. During Week 4, SQLite database support was introduced to provide persistent storage for cards, individual printings, inventory quantities, decks, and assignments.

The goal is to create a practical collection-management application while demonstrating object-oriented programming, data validation, relational database design, and CRUD operations.

## Week 3 — Class Implementation

Week 3 established the application's object-oriented structure and interactive console interface.

Implemented functionality includes:

- Adding, searching, updating, and removing card printings.
- Tracking owned, assigned, and available quantities.
- Creating, updating, viewing, and deleting decks.
- Assigning and unassigning physical card copies.
- Preventing duplicate card-printing records.
- Preventing assignments that exceed available inventory.
- Preventing owned quantities from being reduced below assigned quantities.
- Protecting assigned card printings from deletion.
- Releasing assigned copies when decks are deleted.
- Generating collection and deck reports.

All major Week 3 features were manually tested through the console interface.

The completed Week 3 implementation is preserved in the `SDC320_FP_DeckVault_W3` directory and the `W3` GitHub release.

## Week 4 — Database Implementation

Week 4 extends the application by introducing SQLite database storage.

The database implementation includes:

- SQLite integration through `Microsoft.Data.Sqlite`.
- Automatic creation of the local database.
- Five relational database tables.
- Foreign-key relationships between related records.
- Persistent storage of physical card inventory.
- Persistent storage of deck information and card assignments.
- Loading previously saved records when the application starts.
- Saving successful inventory and deck changes.
- Parameterized SQL statements.
- Database transactions to maintain consistency.
- Preserving existing card, printing, and deck identifiers.

### Persistent Storage

The Week 3 application stored information in memory, meaning all changes were lost when the application closed.

The Week 4 implementation uses a local SQLite database named:

`DeckVault.db`

When DeckVault starts, the application opens the database, creates any missing tables, and reconstructs the saved collection and deck information.

Changes to cards, inventory quantities, decks, and assignments are saved through the repository layer.

This allows users to close and reopen the application without intentionally discarding their collection information.

The implementation is designed for persistence; end-to-end verification is part of the Week 4 testing process.

## Object-Oriented Programming Concepts

**Abstraction:** The abstract `CardEntry` class defines shared properties and behavior for collection entries and deck assignments.

**Inheritance:** `CollectionEntry` and `DeckAssignment` inherit from `CardEntry`.

**Polymorphism:** Derived classes provide different implementations of `Describe()`. The `IReportable` interface also enables different reporting implementations.

**Composition:** The `Deck` class contains a collection of `DeckAssignment` objects, while `CardPrinting` references a `Card`.

**Encapsulation:** Private and protected setters restrict direct modification of important application data.

**Constructors:** Classes use constructors to initialize objects and validate required information.

**Separation of Responsibilities:** `Program.cs` manages user interaction, `InventoryService.cs` handles application rules, and `SqliteRepository.cs` manages database operations.

## SQLite Database Design

DeckVault uses five related SQLite tables.

| Table | Purpose |
|---|---|
| Cards | Stores unique card identities |
| Printings | Stores individual card printings, set codes, and collector numbers |
| Inventory | Tracks the number of physical copies owned |
| Decks | Stores deck names, commanders, and formats |
| DeckCards | Tracks physical card copies assigned to individual decks |

### Database Relationships

- One card can have multiple printings.
- Each printing has an associated inventory quantity.
- One deck can contain multiple card printings.
- One card printing can be assigned to multiple decks.
- The `DeckCards` table connects decks and printings through a many-to-many relationship.

Foreign-key constraints help maintain valid relationships between database records.

Set codes and collector numbers are stored as text to preserve formatting and leading zeros.

### Inventory Calculations

DeckVault calculates available inventory using:

**Available Copies = Owned Copies − Assigned Copies**

Assigned copies are calculated across all decks using a particular printing.

For example, if four copies of a printing are owned and three copies are assigned to decks, one copy remains available.

The application rejects requests that would allocate more copies than are physically owned.

## Database Operations

The SQLite repository supports the application's Create, Read, Update, and Delete operations.

**Create:** Save new card printings, inventory records, decks, and assignments.

**Read:** Retrieve saved cards, owned quantities, decks, and assignments when the application starts.

**Update:** Save changes to owned quantities, deck information, and assigned quantities.

**Delete:** Remove unused printings, deleted decks, and released card assignments.

The repository uses database transactions when saving the application's collection state. A transaction ensures that related database changes either complete together or are rolled back if an error occurs.

## Project Files

The repository contains separate folders for each completed development phase.

```text
SDC320_FP_DeckVault/
│
├── README.md
│
├── SDC320_FP_DeckVault_W3/
│   └── Week 3 class implementation
│
└── SDC320_FP_DeckVault_W4/
    ├── Program.cs
    ├── card.cs
    ├── cardprinting.cs
    ├── cardentry.cs
    ├── collectionentry.cs
    ├── deckassignment.cs
    ├── deck.cs
    ├── inventoryservice.cs
    ├── ireportable.cs
    ├── SqliteRepository.cs
    └── SDC320_FP_DeckVault_W4.csproj
```

### Source File Responsibilities

| File | Purpose |
|---|---|
| Program.cs | Console menu, user interaction, application startup, and persistence calls |
| card.cs | Individual card identities |
| cardprinting.cs | Card printing details |
| cardentry.cs | Abstract base class |
| collectionentry.cs | Owned and available inventory |
| deckassignment.cs | Physical card assignments |
| deck.cs | Deck management and reporting |
| inventoryservice.cs | Business logic, quantity validation, and restoring stored records |
| ireportable.cs | Shared reporting interface |
| SqliteRepository.cs | Database initialization, reading, saving, and transaction management |

## Running the Application

### Requirements

- Windows or another supported .NET environment.
- .NET 10 SDK.
- Visual Studio Code or a compatible C# development environment.
- `Microsoft.Data.Sqlite` NuGet package.

### Clone the Repository

```powershell
git clone https://github.com/adamsmithhisler/SDC320_FP_DeckVault.git
```

### Run the Week 4 Application

Open PowerShell in the cloned repository and enter:

```powershell
cd SDC320_FP_DeckVault_W4

dotnet restore
dotnet build
dotnet run
```

The application initializes its SQLite database and displays the interactive DeckVault menu.

### Launch With Demonstration Data

To populate an empty database with demonstration records:

```powershell
dotnet run -- --demo
```

The demonstration includes two sample card printings and one Commander deck.

If saved cards or decks already exist, demonstration records are not added again.

### Run the Original Week 3 Version

```powershell
cd SDC320_FP_DeckVault_W3

dotnet build
dotnet run -- --demo
```

The original Week 3 version remains an in-memory application and does not provide persistent storage.

## Console Menu

The application provides the following options:

```text
========== DECKVAULT ==========
1. View Card Collection
2. Search for a Card
3. Add a Card or Printing
4. Update Inventory Quantity
5. Remove a Card Printing
6. View and Manage Decks
7. Assign Cards to a Deck
8. Unassign Cards from a Deck
9. Generate Inventory Report
10. Exit
```

Deck management includes listing, creating, viewing, updating, and deleting decks.

## Example Inventory

| Card | Set | Print # | Owned | Assigned | Available |
|---|---|---|---:|---:|---:|
| Sample Card Alpha | TST | 001 | 3 | 2 | 1 |
| Sample Card Beta | TST | 002 | 1 | 0 | 1 |

These records are demonstration data, not actual collection data.

## Testing and Validation

### Week 3 — Completed

Manual testing verified:

- Successful compilation and execution.
- Card searches and printing management.
- Inventory calculations.
- Valid and invalid quantity updates.
- Card assignments and unassignments.
- Prevention of over-allocation.
- Deck creation, modification, and deletion.
- Duplicate printing prevention.
- Protection against deleting assigned cards.
- Inventory and deck reporting.

### Week 4 — Database Verification

The Week 4 testing process includes:

- Successful compilation with SQLite integration.
- Automatic database creation.
- Saving new cards and decks.
- Loading saved records after restarting.
- Updating persistent inventory quantities.
- Saving deck assignments.
- Preventing invalid inventory changes.
- Deleting records and verifying persistent deletion.
- Confirming that card, printing, and deck IDs remain consistent.

Database initialization and repository compilation have succeeded. Full persistence and CRUD testing must be completed before the Week 4 milestone is considered finalized.

## Current Limitations

- DeckVault currently uses a console interface rather than a graphical user interface.
- Card information must be entered manually.
- The application does not retrieve card information from an external Magic: The Gathering API.
- The Week 4 repository uses full-state transactional saving rather than updating individual database rows for each operation.
- The database is stored locally and does not synchronize automatically between computers.

These limitations do not prevent the application from demonstrating the required course concepts.

## Project Development

| Week | Development Phase | Status |
|---|---|---|
| Week 1 | Project Proposal | Completed |
| Week 2 | Application and Database Design | Completed |
| Week 3 | Object-Oriented Class Implementation | Completed |
| Week 4 | SQLite Database Implementation | Implementation in progress |
| Week 5 | Final Testing, Documentation, and Submission | Planned |

## GitHub Releases

**Week 3 — Class Implementation**

Tag: `W3`

https://github.com/adamsmithhisler/SDC320_FP_DeckVault/releases/tag/W3

**Week 4 — Database Implementation**

Planned tag: `Phase-2`

Release to be published after successful testing and final commit.

## Next Development Phase

Week 5 will focus on final testing, reviewing instructor feedback, confirming requirement coverage, improving documentation, and preparing the completed DeckVault application for final submission.

---

**Author:** Adam Smithhisler  
**Course:** SDC320  
**Institution:** ECPI University  
**Repository:** https://github.com/adamsmithhisler/SDC320_FP_DeckVault  
**Project:** DeckVault — MTG Collection Manager
