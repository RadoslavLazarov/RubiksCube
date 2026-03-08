using RubiksCube.Domain.Enums;

namespace RubiksCube.Domain.Models;

public record Move(FaceName Face, RotationDirection Direction)
{
    public static Move Parse(string notation)
    {
        if (string.IsNullOrWhiteSpace(notation))
            throw new ArgumentException("Move notation cannot be empty", nameof(notation));

        notation = notation.Trim();
        bool isCounterClockwise = notation.EndsWith('\'');
        char faceLetter = char.ToUpper(notation[0]);
        
        FaceName face = faceLetter switch
        {
            'F' => FaceName.Front,
            'R' => FaceName.Right,
            'U' => FaceName.Up,
            'B' => FaceName.Back,
            'L' => FaceName.Left,
            'D' => FaceName.Down,
            _ => throw new ArgumentException($"Invalid face letter: {faceLetter}. Expected F, R, U, B, L, or D.", nameof(notation))
        };

        var direction = isCounterClockwise 
            ? RotationDirection.CounterClockwise 
            : RotationDirection.Clockwise;

        return new Move(face, direction);
    }

    public static IReadOnlyList<Move> ParseSequence(string sequence)
    {
        if (string.IsNullOrWhiteSpace(sequence))
            return [];

        return sequence
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(Parse)
            .ToList();
    }

    public override string ToString()
    {
        char faceChar = Face switch
        {
            FaceName.Front => 'F',
            FaceName.Right => 'R',
            FaceName.Up => 'U',
            FaceName.Back => 'B',
            FaceName.Left => 'L',
            FaceName.Down => 'D',
            _ => '?'
        };

        return Direction == RotationDirection.CounterClockwise 
            ? $"{faceChar}'" 
            : faceChar.ToString();
    }
}
