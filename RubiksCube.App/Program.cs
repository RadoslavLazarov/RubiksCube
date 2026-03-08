using RubiksCube.Domain.Models;
using RubiksCube.Domain.Services;

string moveSequence = GetMoveSequence(args);

var cube = new Cube();

Console.WriteLine("══════════════════════════════════════════════════════");
Console.WriteLine("           RUBIK'S CUBE SIMULATOR                     ");
Console.WriteLine("══════════════════════════════════════════════════════");
Console.WriteLine();
Console.WriteLine("Cube Orientation: Front=Green, Right=Red, Up=White");
Console.WriteLine();
Console.WriteLine("═══════════════════════════════════════════════════════");
Console.WriteLine("INITIAL STATE (Solved Cube):");
Console.WriteLine("═══════════════════════════════════════════════════════");
Console.WriteLine();
Console.WriteLine(CubePrinter.ToExplodedView(cube));

var moves = Move.ParseSequence(moveSequence);
Console.WriteLine("═══════════════════════════════════════════════════════");
Console.WriteLine($"APPLYING MOVES: {moveSequence}");
Console.WriteLine("═══════════════════════════════════════════════════════");
Console.WriteLine();

foreach (var move in moves)
{
    string directionText = move.Direction == RubiksCube.Domain.Enums.RotationDirection.Clockwise 
        ? "clockwise" 
        : "counter-clockwise";
    Console.WriteLine($"  → {move.Face} face {directionText} 90°");
}

cube.Apply(moves);

Console.WriteLine();
Console.WriteLine("═══════════════════════════════════════════════════════");
Console.WriteLine("FINAL STATE:");
Console.WriteLine("═══════════════════════════════════════════════════════");
Console.WriteLine();
Console.WriteLine(CubePrinter.ToExplodedView(cube));

Console.WriteLine("═══════════════════════════════════════════════════════");
Console.WriteLine("Legend: W=White, Y=Yellow, G=Green, B=Blue, R=Red, O=Orange");
Console.WriteLine("═══════════════════════════════════════════════════════");

static string GetMoveSequence(string[] args)
{
    const string defaultSequence = "F R' U B' L D'";
    
    if (args.Length == 0)
        return defaultSequence;
    
    if (args.Length == 1 && args[0].Contains(' '))
        return args[0];
    
    return string.Join(" ", args);
}

