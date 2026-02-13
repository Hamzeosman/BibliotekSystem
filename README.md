\# Bibliotekssystem



Ett konsolbaserat bibliotekssystem byggt i C# som demonstrerar objektorienterade principer.



\## Funktioner



\- Hantera böcker med ISBN, titel, författare och utgivningsår

\- Registrera medlemmar

\- Låna och returnera böcker

\- Sök efter böcker (titel, författare, ISBN)

\- Statistik över utlåning och mest aktiva låntagare

\- Sortering av böcker efter titel och år



\## Teknisk stack



\- C# / .NET 8.0

\- xUnit för enhetstester

\- Objektorienterad design med komposition



\## Hur man kör projektet

```bash

\# Klona repositoryt

git clone https://github.com/Hamzeosman/BibliotekSystem.git



\# Navigera till projektmappen

cd BibliotekSystem



\# Bygg projektet

dotnet build



\# Kör applikationen

dotnet run --project BibliotekSystem.App



\# Kör testerna

dotnet test

```



\## Projektstruktur

```

BibliotekSystem/

├── BibliotekSystem.App/        # Huvudapplikation

│   ├── Program.cs              # Konsolmeny och main-metod

│   ├── Book.cs                 # Bok-klass

│   ├── Member.cs               # Medlem-klass

│   ├── Loan.cs                 # Lån-klass

│   ├── Library.cs              # Huvudklass som samordnar allt

│   ├── BookCatalog.cs          # Hanterar boksamlingen

│   ├── MemberRegistry.cs       # Hanterar medlemmar

│   ├── LoanManager.cs          # Hanterar utlåning

│   └── ISearchable.cs          # Interface för sökning

└── BibliotekSystem.Tests/      # Enhetstester

&nbsp;   ├── BookTests.cs            # Tester för Book-klassen

&nbsp;   ├── LoanTests.cs            # Tester för Loan-klassen

&nbsp;   ├── SearchTests.cs          # Tester för ISearchable

&nbsp;   ├── LibraryStatisticsTests.cs   # Tester för statistik

&nbsp;   ├── MemberTests.cs          # Tester för Member-klassen

&nbsp;   └── LibraryTests.cs         # Integrationstester

```



\## Tester



Projektet innehåller \*\*23 enhetstester\*\* som täcker:

\- ✅ Book-klassen (3 tester)

\- ✅ Loan-klassen (3 tester)

\- ✅ Sökning med ISearchable (3 tester)

\- ✅ Statistik och algoritmer (5 tester)

\- ✅ Member-klassen (4 tester)

\- ✅ Felhantering och integration (5 tester)



Kör alla tester med:

```bash

dotnet test

```



\## Design och arkitektur



\### Komposition

Projektet använder komposition istället för arv:

\- \*\*Library\*\* - Huvudklass som samordnar alla delar

\- \*\*BookCatalog\*\* - Ansvarar för boksamlingen

\- \*\*MemberRegistry\*\* - Ansvarar för medlemsregistret

\- \*\*LoanManager\*\* - Ansvarar för utlåningslogik



\### Inkapsling

\- Properties använder `init` för värden som inte ska ändras efter skapande (t.ex. ISBN, MemberId)

\- Privata fält med publika metoder för kontrollerad åtkomst

\- `IReadOnlyList` för att exponera samlingar utan att tillåta ändringar utifrån



\### Polymorfism

\- `ISearchable` interface implementeras av `Book` och `Member`

\- Enhetlig sökning för olika typer av objekt



\### SOLID-principer

\- \*\*Single Responsibility\*\*: Varje klass har ett tydligt ansvar

\- \*\*Open/Closed\*\*: Lätt att lägga till nya typer av sökbara objekt

\- \*\*Interface Segregation\*\*: `ISearchable` har endast en metod

\- \*\*Dependency Inversion\*\*: Library beror på abstraktioner



\## Uppfyllda krav



\### Del 1: Klasser och inkapsling ✅

\- Book, Member, Loan med korrekt inkapsling

\- Properties med lämpliga åtkomstnivåer

\- Konstruktorer med validering



\### Del 2: Komposition ✅

\- Library-objekt med BookCatalog, MemberRegistry och LoanManager

\- Tydlig separation of concerns



\### Del 3: Interface och polymorfism ✅

\- ISearchable implementerat i Book och Member

\- Enhetlig sökning



\### Del 4: Algoritmer ✅

\- Sökfunktion (titel, författare, ISBN)

\- Sortering (alfabetiskt och efter år)

\- Statistik (totalt, utlånade, mest aktiv låntagare)



\### Del 5: Enhetstester ✅

\- 23 tester (krav: minst 10)

\- AAA-mönster (Arrange, Act, Assert)

\- Theory med InlineData för parametriserade tester

\- Tester för felhantering och edge cases



\## Författare



Hamze Osman





