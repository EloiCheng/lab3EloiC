# Lab3EloiC – Book Class (C# Console Application)

**Author:** Eloi Cheng
**Course:** Oriented Analysis and Design with UML – Lab 3 (individual)

## Description
A simple C# console application (.NET 8) with a `Book` class.
A book has properties (title, author, pages, price, availability) and methods to
display its information, borrow it, return it and calculate a discounted price.

## Project setup (steps followed)
1. Created a new C# Console App named `Lab3EloiC` (PascalCase, no spaces).
2. Replaced the top-level statements with the full classical C# template (`namespace` / `class Program` / `static void Main`).
3. Renamed the namespace from `MyApp` to `Lab3EloiC` (same as the folder name).
4. Added a new class `Book` in its own file `Book.cs`.

## How to run
- **Visual Studio:** open `Lab3EloiC.sln`, then press **F5**.
- **Command line:** `dotnet run --project Lab3EloiC`

## UML Class Diagram

```mermaid
classDiagram
    class Book {
        -int bookCount$
        -double price
        +string Title
        +string Author
        +int Pages
        +double Price
        +bool IsAvailable
        +Book()
        +Book(title: string, author: string, pages: int, price: double)
        +DisplayInfo() void
        +Borrow(name: string) void
        +Return() void
        +GetPriceWithDiscount(percent: double) double
        +GetBookCount()$ int
    }
    class Program {
        -Main(args: string[])$ void
    }
    Program ..> Book : uses
```

## Concepts used
| Concept | Where |
|---|---|
| Data types | `string`, `int`, `double`, `bool` |
| Properties (auto getter/setter) | `Title`, `Author`, `Pages`, `IsAvailable` |
| Full getter/setter with a private field | `Price` (a negative price becomes 0) |
| Default and parameterized constructors | `Book()` and `Book(title, author, pages, price)` |
| `void` methods | `DisplayInfo()`, `Borrow()`, `Return()` |
| Method with a return value | `GetPriceWithDiscount()` returns a `double` |
| Static field and static method | `bookCount`, `GetBookCount()` |
