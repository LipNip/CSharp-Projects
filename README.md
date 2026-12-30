# C# Projects

A collection of C# (.NET 10) console projects and coursework exercises covering language fundamentals, OOP, interfaces, design patterns, delegates, lambdas, and events.

## Solution Structure

All projects are included in [`C#.slnx`](C%23.slnx).

### Fundamentals & Strings
| Project | Description |
| --- | --- |
| [`NumberRepeater`](NumberRepeater) | Input validation loop for positive bounds `A < B` and nested loop number output |
| [`MatrixRowMin`](MatrixRowMin) | Generates a random 2D integer matrix (7x8) and finds the minimum value in each row |
| [`StringOperations`](StringOperations) | Interactive console menu for searching, replacing, and deleting words in text |
| [`StringStatistics`](StringStatistics) | Counts total symbols, uppercase/lowercase letters, digits, and whitespace characters |
| [`ColoredPrint`](ColoredPrint) | Console text printer using a `Colors` enum with `ArgumentOutOfRangeException` handling |
| [`TrainStruct`](TrainStruct) | `Train` struct array input with search by train number and exception handling |

### OOP, Properties, Indexers & Operators
| Project | Description |
| --- | --- |
| [`CarManagement_Classes`](CarManagement_Classes) | `partial class Car` with static fields/constructor, overloaded constructors, validation, and comparison |
| [`HomeLibrary`](HomeLibrary) | `Book` and `Library` classes supporting add, remove, and search by title, author, genre, or year |
| [`SevenWonders`](SevenWonders) | Separate classes for each of the Seven Wonders of the Ancient World in a shared namespace |
| [`LaptopShop`](LaptopShop) | `Shop` class with overloaded indexers (`int`, `string`, `double`) and price validation |
| [`PointOperators`](PointOperators) | 2D `Point` class with overloaded `-` (distance), `==`, `!=`, `++`, and `--` operators |
| [`DocumentWorkerApp`](DocumentWorkerApp) | Inheritance and method overriding (`DocumentWorker`, `ProDocumentWorker`, `ExpertDocumentWorker`) |
| [`SolarSystemList`](SolarSystemList) | `CelestialBody` hierarchy (`Planet`, `Satellite`) with volume/surface area calculations, heaviest-planet lookup, and search |

### Interfaces & Design Patterns
| Project | Description |
| --- | --- |
| [`GeometryFigures`](GeometryFigures) | Abstract `Figure` base class and `IMove` interface implemented by `Line`, `Triangle`, `Rectangle`, and `Circle` |
| [`MediaPlayer`](MediaPlayer) | Explicit interface implementation resolving member conflicts between `IPlayable` and `IRecodable` |
| [`ShapeBridge`](ShapeBridge) | Bridge design pattern separating shapes (`Square`, `Triangle`, `Pentagon`) from line styles (`DotLine`, `DashDotLine`) |
| [`CustomList`](CustomList) | Custom generic `MyList<T>` implementing `IEnumerable` with dynamic resizing, indexer, `Add`/`RemoveAt`, and `MyListEnumerator<T>` |

### Delegates, Lambdas & Events
| Project | Description |
| --- | --- |
| [`019Delegates`](019Delegates) | Custom delegates and generic `MyAction<T>` used to iterate over a `Student` array |
| [`020_Lamdba`](020_Lamdba) | Delegates, lambda notes, and generic `MyPredicate<T>` filtering integers |
| [`021_Events`](021_Events) | Event-driven examples: `Counter`, `Person`/`Shop` (`BuyEventArgs`), and `Ping`/`Pong` (`PingPongEventArgs`) |
| [`DelegatesAndLambdas`](DelegatesAndLambdas) | Anonymous method (average of 3 ints), lambda arithmetic operators (`+`, `-`, `*`, `/`), and lambda expression (square) |
| [`SessionEvents`](SessionEvents) | Event notification when a `Student` completes a session (`SessionCompletedEventArgs`) handled by `Parent` |
| [`ShopEvents`](ShopEvents) | Age-check event example using a custom delegate between `Person` and `Shop` |
| [`LoginEvents`](LoginEvents) | Event-based user login authentication (`LoginEventArgs`) between `User` and `Register` |
| [`PingPong`](PingPong) | Alternating `Ping`/`Pong` event exchange using `EventHandler<PingPongEventArgs>` |
| [`PropertyChangedEvents`](PropertyChangedEvents) | Custom `IPropertyChanged` interface and `PropertyEventArgs` tracking `Product` property changes |

### Starter Templates
| Project | Description |
| --- | --- |
| [`Testt`](Testt) | Scratch .NET 10 console project |

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or newer)
- Visual Studio 2022/2026, Rider, or VS Code with C# support (optional)

## Build & Run

Build the entire solution:

```bash
dotnet build "C#.slnx"
```

Run a specific project:

```bash
dotnet run --project GeometryFigures
```

## License

No license specified — all rights reserved unless stated otherwise.
