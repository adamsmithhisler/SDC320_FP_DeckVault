
# DeckVault — MTG Collection Manager

**Developer:** Adam Smithhisler
**Version:** 1.0
**Language:** C#
**Framework:** .NET 10
**Database:** SQLite

## Project Overview

DeckVault is a collection management application designed
for Magic: The Gathering players who maintain physical card
collections and multiple decks.

Managing multiple decks can make it difficult to determine
which physical cards are owned, assigned to existing decks,
or available for new deck construction.

DeckVault addresses this problem by connecting physical card
inventory with deck assignments through a centralized,
persistent database.

## Application Features

- Create and manage card inventory.
- Track individual card printings.
- Search by card name, set code, or collector number.
- Update physical inventory quantities.
- Create, update, and delete decks.
- Assign and unassign physical cards.
- Calculate owned, assigned, and available quantities.
- Prevent duplicate printing records.
- Prevent inventory over-allocation.
- Generate collection and deck reports.
- Save collection information using SQLite.

## Technology

- C#
- .NET 10
- SQLite
- Microsoft.Data.Sqlite
- Visual Studio Code
- Git and GitHub

## Application Architecture

DeckVault uses three primary application layers.

| Layer | Component |
|---|---|
| Presentation | Program.cs |
| Business Logic | InventoryService.cs |
| Data Storage | SqliteRepository.cs |

Separating these responsibilities improves maintainability
and provides a foundation for future development.

## Object-Oriented Programming

| Concept | Implementation |
|---|---|
| Abstraction | Abstract CardEntry class |
| Inheritance | CollectionEntry and DeckAssignment |
| Composition | Deck contains DeckAssignment objects |
| Polymorphism | Overridden Describe methods and IReportable |
| Interfaces | IReportable reporting contract |
| Constructors | Initialization and validation of objects |
| Encapsulation | Controlled access to object properties |
| Access Specifiers | Public, private, protected, and internal |

## SQLite Database Design

DeckVault uses five related database tables.

| Table | Responsibility |
|---|---|
| Cards | Unique card identities |
| Printings | Individual card printings |
| Inventory | Physical quantities owned |
| Decks | Deck information |
| DeckCards | Card assignments to decks |

Database relationships maintain consistency between card
identities, printings, physical quantities, and deck
assignments.

Parameterized SQL statements are used when saving records.
Database transactions ensure that related changes are
committed together.

## CRUD Operations

### Create

Add new cards, printings, decks, and card assignments.

### Read

Retrieve saved inventory, search card records, and display
collection and deck reports.

### Update

Modify owned quantities, deck information, and assigned
card quantities.

### Delete

Remove unused card printings, delete decks, and release
physical card assignments.

## Inventory Management

Available inventory is calculated using:

Available Copies = Owned Copies - Assigned Copies

For example, if three copies of a card are owned and two
copies are assigned to a deck, only one copy remains
available.

DeckVault prevents users from assigning more copies than
are physically owned or reducing owned quantities below
the number already assigned.

## Running DeckVault

### Requirements

- .NET 10 SDK
- Compatible C# development environment

### Build and Run

From the repository root:

    cd DeckVault
    dotnet restore
    dotnet build
    dotnet run

To initialize an empty database with demonstration data:

    dotnet run -- --demo

The SQLite database is created automatically when the
application starts.

## User Interface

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

### Example User Input

To add a card printing, select option 3 and provide the
following information:

    Card name: Sol Ring
    Set code: CMM
    Collector number: 0396
    Copies owned: 3

The application creates the printing and saves the
inventory information to SQLite.

### Example Inventory Output

| Card | Set | Owned | Assigned | Available |
|---|---|---:|---:|---:|
| Sample Card Alpha | TST | 3 | 2 | 1 |
| Sample Card Beta | TST | 1 | 0 | 1 |

## Development History

| Phase | Implementation |
|---|---|
| Proposal | Application concept and requirements |
| Design | Class architecture and database design |
| Phase 1 | Object-oriented class implementation |
| Phase 2 | SQLite database integration |
| Phase 3 | Final testing and portfolio preparation |

Previous development versions are preserved within the
repository for reference.

## Testing and Validation

Testing focuses on the following application behaviors:

- Successful application compilation and execution.
- Card creation, searching, modification, and removal.
- Deck creation, modification, and removal.
- Inventory quantity calculations.
- Card assignment validation.
- SQLite database creation.
- Persistent storage and retrieval.
- Database and foreign-key integrity.

The application has successfully compiled and executed.
The saved demonstration database has also passed SQLite
integrity and foreign-key checks.

## Project Demonstration

A video demonstration provides an overview of the
application architecture, source code, inventory
management features, and SQLite implementation.

[Watch the DeckVault Demonstration](INSERT_YOUTUBE_URL_HERE)

## Future Development

Potential future enhancements include:

- Graphical user interface.
- Scryfall API integration.
- Automated card information retrieval.
- Collection import and export.
- Card pricing information.
- Commander deck legality validation.
- Additional reporting features.
- Cloud synchronization.

## Project Summary

DeckVault was developed to solve a practical problem
experienced by Magic: The Gathering players who maintain
multiple decks and large physical card collections.

The project progressed from an initial proposal through
application design, object-oriented class implementation,
database integration, and final portfolio preparation.

The completed application brings together abstraction,
inheritance, composition, polymorphism, constructors,
access specifiers, relational database design, and
persistent CRUD operations.

One of the most valuable aspects of developing DeckVault
was applying classroom programming concepts to an
application that relates directly to one of my hobbies.

The project establishes a foundation that I can continue
developing beyond its original academic requirements.
Future improvements could transform DeckVault from a
console-based collection manager into a more comprehensive
collection and deck management platform.

---

Developed by Adam Smithhisler.
