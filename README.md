# Bibliotekssystem - Del 1 & 2

Ett komplett bibliotekssystem byggt i C# som demonstrerar objektorienterade principer, Entity Framework Core och Blazor.

## Projektöversikt

Detta projekt är uppdelat i två delar:
- **Del 1**: Konsolbaserat system med OOP-principer och enhetstester
- **Del 2**: Webbapplikation med Entity Framework Core och Blazor

## Teknisk Stack

- **Språk**: C# / .NET 9.0
- **Databas**: SQLite med Entity Framework Core 9.0
- **Frontend**: Blazor Server
- **Testramverk**: xUnit
- **Arkitektur**: Repository Pattern med Dependency Injection

## Projektstruktur
```
BibliotekSystem/
├── BibliotekSystem.App/          # Del 1 - Konsolapplikation (legacy)
├── LibrarySystem.Core/            # Domänmodeller och interfaces
│   ├── Models/
│   │   ├── Book.cs
│   │   ├── Member.cs
│   │   └── Loan.cs
│   └── Interfaces/
│       ├── IBookRepository.cs
│       ├── IMemberRepository.cs
│       ├── ILoanRepository.cs
│       └── ISearchable.cs
├── LibrarySystem.Data/            # Entity Framework och dataåtkomst
│   ├── LibraryContext.cs
│   ├── LibraryContextFactory.cs
│   ├── Migrations/
│   └── Repositories/
│       ├── BookRepository.cs
│       ├── MemberRepository.cs
│       └── LoanRepository.cs
├── LibrarySystem.Web/             # Blazor Server webbapplikation
│   ├── Components/
│   │   ├── Layout/
│   │   └── Pages/
│   │       ├── Home.razor
│   │       ├── Books.razor
│   │       ├── BookDetails.razor
│   │       ├── AddBook.razor
│   │       ├── Members.razor
│   │       └── Loans.razor
│   └── wwwroot/
└── BibliotekSystem.Tests/         # Enhetstester (48 tester)
    ├── BookTests.cs
    ├── LoanTests.cs
    ├── SearchTests.cs
    ├── LibraryStatisticsTests.cs
    ├── MemberTests.cs
    ├── LibraryTests.cs
    ├── BookRepositoryTests.cs
    ├── LoanRepositoryTests.cs
    └── MemberRepositoryTests.cs
```

## Funktioner

### Del 1 - Konsolapplikation (Objektorienterad Design)
- ✅ Hantera böcker med ISBN, titel, författare och utgivningsår
- ✅ Registrera medlemmar
- ✅ Låna och returnera böcker
- ✅ Sök efter böcker (titel, författare, ISBN)
- ✅ Statistik över utlåning och mest aktiva låntagare
- ✅ Sortering av böcker efter titel och år
- ✅ 33 enhetstester med AAA-mönster

### Del 2 - Webbapplikation (Entity Framework & Blazor)
- ✅ Persistent datalagring med SQLite-databas
- ✅ Entity Framework Core med Migrations
- ✅ Repository Pattern för dataåtkomst
- ✅ Blazor Server webbgränssnitt med 6 sidor
- ✅ Realtidsuppdateringar och statistik
- ✅ Formulärvalidering med DataAnnotations
- ✅ Responsiv design med Bootstrap
- ✅ Sök- och sorteringsfunktionalitet
- ✅ 15 nya enhetstester för repositories (totalt 48 tester)

## Arkitektur och Design

### Repository Pattern
Projektet implementerar Repository Pattern för att separera dataåtkomst från affärslogik:
```csharp
public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<Book?> GetByISBNAsync(string isbn);
    Task AddAsync(Book book);
    Task UpdateAsync(Book book);
    Task DeleteAsync(int id);
    Task<IEnumerable<Book>> SearchAsync(string searchTerm);
}
```

### Entity Framework Relationer
- **Book** ↔ **Loan** (One-to-Many)
- **Member** ↔ **Loan** (One-to-Many)
- Cascade delete är avstängd (Restrict) för att förhindra oavsiktlig dataförlust

### Dependency Injection
Services registreras i `Program.cs`:
```csharp
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<ILoanRepository, LoanRepository>();
```

## Databasmodell

### Tabeller
- **Books**: ISBN (unique), Title, Author, PublishedYear, IsAvailable
- **Members**: MemberId (unique), Name, Email, MemberSince
- **Loans**: BookId (FK), MemberId (FK), LoanDate, DueDate, ReturnDate

### Seed Data
Databasen innehåller initialt:
- 5 böcker (Tolkien, Rowling, Orwell)
- 3 medlemmar
- Inga aktiva lån

## Tester

Projektet innehåller **48 enhetstester** fördelade på:

### Del 1 (33 tester)
- **BookTests**: 3 tester - konstruktor, tillgänglighet, GetInfo
- **LoanTests**: 3 tester - försenade lån, returnerade lån
- **SearchTests**: 3 tester - sökning med ISearchable
- **LibraryStatisticsTests**: 5 tester - statistik och sortering
- **MemberTests**: 4 tester - medlemshantering
- **LibraryTests**: 5 tester - felhantering och integration
- **Övriga**: 10 tester

### Del 2 (15 nya tester)
- **BookRepositoryTests**: 8 tester - CRUD, sökning, statistik
- **LoanRepositoryTests**: 4 tester - aktiva/försenade lån, retur
- **MemberRepositoryTests**: 3 tester - CRUD, sökning

Alla tester använder:
- ✅ AAA-mönster (Arrange, Act, Assert)
- ✅ InMemory-databas för isolerade tester
- ✅ Async/await för asynkrona operationer
- ✅ Theory med InlineData för parametriserade tester

## Hur man kör projektet

### Förutsättningar
- .NET 9.0 SDK eller senare
- Git (för kloning)

### Installation
```bash
# Klona repositoryt
git clone https://github.com/Hamzeosman/BibliotekSystem.git

# Navigera till projektmappen
cd BibliotekSystem

# Återställ NuGet-paket
dotnet restore

# Bygg projektet
dotnet build
```

### Kör webbapplikationen (Del 2 - Blazor)
```bash
# Kör Blazor-applikationen
dotnet run --project LibrarySystem.Web

# Öppna webbläsaren på: http://localhost:5112
```

### Kör konsolapplikationen (Del 1 - Legacy)
```bash
dotnet run --project BibliotekSystem.App
```

### Kör testerna
```bash
# Kör alla tester
dotnet test

# Kör tester med detaljerad output
dotnet test --verbosity normal
```

### Skapa databasen manuellt (om behövs)
```bash
# Skapa migration
dotnet ef migrations add InitialCreate --project LibrarySystem.Data --startup-project LibrarySystem.Web

# Uppdatera databasen
dotnet ef database update --project LibrarySystem.Data --startup-project LibrarySystem.Web
```

## Screenshots

### Startsida
![Startsida med statistik](screenshots/home.png)

### Boklista
![Boklista med sök och sortering](screenshots/books.png)

### Bokdetaljer
![Bokdetaljer och lånehistorik](screenshots/book-details.png)

### Lägg till bok
![Formulär med validering](screenshots/add-book.png)

### Medlemmar
![Medlemslista](screenshots/members.png)

### Lån
![Hantera utlåning](screenshots/loans.png)

## Lärandemål

### Del 1 - Objektorienterad Programmering
- ✅ Klasser och objekt
- ✅ Inkapsling med properties
- ✅ Komposition (Library, BookCatalog, MemberRegistry, LoanManager)
- ✅ Polymorfism med interfaces (ISearchable)
- ✅ SOLID-principer

### Del 2 - Ramverk och Databaser
- ✅ Entity Framework Core konfiguration
- ✅ Code First migrations
- ✅ Repository Pattern
- ✅ Blazor Server komponenter
- ✅ Dependency Injection
- ✅ Asynkron programmering
- ✅ Formulärvalidering

## 🛠️ SOLID-principer

Projektet följer SOLID-principerna:

- **Single Responsibility**: Varje repository ansvarar för sin egen entitet
- **Open/Closed**: Lätt att lägga till nya repositories utan att ändra befintlig kod
- **Liskov Substitution**: Repositories kan bytas ut via interfaces
- **Interface Segregation**: ISearchable har endast en metod
- **Dependency Inversion**: Controllers och services beror på abstraktioner (interfaces)

## 📊 Testresultat
```
Test summary: total: 48; failed: 0; succeeded: 48; skipped: 0
Build succeeded with 1 warning(s) in 5,3s
```

Alla 48 tester passerar framgångsrikt! ✅

## 🔧 Tekniska detaljer

### NuGet-paket
- Microsoft.EntityFrameworkCore 9.0.0
- Microsoft.EntityFrameworkCore.Sqlite 9.0.0
- Microsoft.EntityFrameworkCore.Design 9.0.0
- Microsoft.EntityFrameworkCore.InMemory 9.0.0 (för tester)
- xUnit 2.9.2

### Databasanslutning
SQLite: `Data Source=library.db`

## Författare

**Hamze Osman**

- GitHub: [@Hamzeosman](https://github.com/Hamzeosman)
- Repository: [BibliotekSystem](https://github.com/Hamzeosman/BibliotekSystem)






