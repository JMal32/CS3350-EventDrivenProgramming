# CS3350 — Event-Driven Programming (Spring 2026)

C# coursework for Event-Driven Programming. The course mixes algorithmic
problem-solving (CodinGame-style puzzles), VBA automation in Excel, and
event-driven C# projects culminating in a state-machine-based final project.

## Course topics

- Event-driven programming concepts (event loops, handlers, state)
- C# and the .NET runtime
- VBA automation in Excel (`*.xlsm` workbooks)
- Algorithmic problem-solving (CodinGame puzzles)
- Multi-stage refactoring: procedural → object-oriented → event-driven → state machine

## Repository layout

### Sandbox / intro projects
| Folder | Description |
|---|---|
| `firstProg/` | First C# program |
| `EDEventIntro/` | First event-driven C# example |
| `csharp-test/` | C# scratch project |

### CodinGame puzzles (root)
Standalone `.cs` files solving CodinGame problems:
- `powerofthor.cs` — Power of Thor
- `temperatures.cs` — Temperatures
- `marsLander.cs`, `marsLander2.cs` — Mars Lander
- `stockexchange.cs` — Stock Exchange Losses
- `videoEncoder.cs` — Video Comment Feed
- `mandelbrot.cs` — Mandelbrot Set (HW2)

### Homework
| Item | Description |
|---|---|
| `HW0*.docx` | Course intro / setup |
| `HW1-GoblinGrenades.docx`, `HW1-VBA Automation.xlsm` | VBA homework — Goblin Grenades |
| `HW2-Mandelbrot.docx`, `Mandelbrot Set.exe` | Mandelbrot set renderer |
| `MarsLander2HW2/` | Mars Lander 2 — procedural and OO solutions |
| `HW3B Kaldav Events/` | Mars Lander 2 (KALDAV) — event-driven refactor |
| `HW3C Kaldav State Machine/` | Mars Lander 2 (KALDAV) — state-machine refactor |

### Final project
| Folder | Description |
|---|---|
| `FinalProject/` | Final project on the ML3 (Mars Lander 3) state-machine system, including report, code, and presentation materials |

## Build

The C# projects target .NET and can be built/run with:

```sh
dotnet build
dotnet run --project firstProg
```

## Author

Justin Malone — [@JMal32](https://github.com/JMal32)
