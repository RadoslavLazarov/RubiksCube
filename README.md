# Rubik's Cube Simulator

A .NET 9 console application that simulates a 3×3 Rubik's Cube with face rotation mechanics.

## Prerequisites

- .NET 9 SDK - [Download](https://dotnet.microsoft.com/download)

## Build & Run

```bash
# Build
dotnet build

# Run tests
dotnet test

# Run with default sequence (F R' U B' L D')
dotnet run --project RubiksCube.App

# Run with custom moves
dotnet run --project RubiksCube.App -- "F R U"
```

## Cube Orientation

Standard orientation matching rubiks-cube-solver.com:

| Face | Color  |
| ---- | ------ |
| F    | Green  |
| B    | Blue   |
| U    | White  |
| D    | Yellow |
| L    | Orange |
| R    | Red    |

## Move Notation

- `F, R, U, B, L, D` - Clockwise 90°
- `F', R', U', B', L', D'` - Counter-clockwise 90°

## Output Format

Exploded view:

```
       U U U
       U U U
       U U U
L L L F F F R R R B B B
L L L F F F R R R B B B
L L L F F F R R R B B B
       D D D
       D D D
       D D D
```

Legend: W=White, Y=Yellow, G=Green, B=Blue, R=Red, O=Orange
