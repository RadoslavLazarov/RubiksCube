using FluentAssertions;
using RubiksCube.Domain.Enums;
using RubiksCube.Domain.Models;
using Xunit;

namespace RubiksCube.Tests;

public class MoveTests
{
    [Theory]
    [InlineData("F", FaceName.Front, RotationDirection.Clockwise)]
    [InlineData("R", FaceName.Right, RotationDirection.Clockwise)]
    [InlineData("U", FaceName.Up, RotationDirection.Clockwise)]
    [InlineData("B", FaceName.Back, RotationDirection.Clockwise)]
    [InlineData("L", FaceName.Left, RotationDirection.Clockwise)]
    [InlineData("D", FaceName.Down, RotationDirection.Clockwise)]
    [InlineData("F'", FaceName.Front, RotationDirection.CounterClockwise)]
    [InlineData("R'", FaceName.Right, RotationDirection.CounterClockwise)]
    [InlineData("U'", FaceName.Up, RotationDirection.CounterClockwise)]
    [InlineData("B'", FaceName.Back, RotationDirection.CounterClockwise)]
    [InlineData("L'", FaceName.Left, RotationDirection.CounterClockwise)]
    [InlineData("D'", FaceName.Down, RotationDirection.CounterClockwise)]
    public void Parse_ValidNotation_ReturnsCorrectMove(string notation, FaceName expectedFace, RotationDirection expectedDirection)
    {
        var move = Move.Parse(notation);
        
        move.Face.Should().Be(expectedFace);
        move.Direction.Should().Be(expectedDirection);
    }

    [Theory]
    [InlineData("f", FaceName.Front)]
    [InlineData("r", FaceName.Right)]
    [InlineData("f'", FaceName.Front)]
    public void Parse_LowercaseNotation_ParsesCorrectly(string notation, FaceName expectedFace)
    {
        var move = Move.Parse(notation);
        
        move.Face.Should().Be(expectedFace);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Parse_EmptyOrWhitespace_ThrowsArgumentException(string notation)
    {
        var action = () => Move.Parse(notation);
        action.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("X")]
    [InlineData("Z")]
    [InlineData("1")]
    public void Parse_InvalidFaceLetter_ThrowsArgumentException(string notation)
    {
        var action = () => Move.Parse(notation);
        action.Should().Throw<ArgumentException>().WithMessage("*Invalid face letter*");
    }

    [Fact]
    public void ParseSequence_ValidSequence_ReturnsAllMoves()
    {
        const string sequence = "F R' U B' L D'";
        
        var moves = Move.ParseSequence(sequence);
        
        moves.Should().HaveCount(6);
        moves[0].Should().Be(new Move(FaceName.Front, RotationDirection.Clockwise));
        moves[1].Should().Be(new Move(FaceName.Right, RotationDirection.CounterClockwise));
        moves[2].Should().Be(new Move(FaceName.Up, RotationDirection.Clockwise));
        moves[3].Should().Be(new Move(FaceName.Back, RotationDirection.CounterClockwise));
        moves[4].Should().Be(new Move(FaceName.Left, RotationDirection.Clockwise));
        moves[5].Should().Be(new Move(FaceName.Down, RotationDirection.CounterClockwise));
    }

    [Fact]
    public void ParseSequence_EmptyString_ReturnsEmptyList()
    {
        var moves = Move.ParseSequence("");
        
        moves.Should().BeEmpty();
    }

    [Fact]
    public void ToString_ReturnsStandardNotation()
    {
        new Move(FaceName.Front, RotationDirection.Clockwise).ToString().Should().Be("F");
        new Move(FaceName.Right, RotationDirection.CounterClockwise).ToString().Should().Be("R'");
        new Move(FaceName.Up, RotationDirection.Clockwise).ToString().Should().Be("U");
    }
}
