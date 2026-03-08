using FluentAssertions;
using RubiksCube.Domain.Enums;
using RubiksCube.Domain.Models;
using Xunit;

namespace RubiksCube.Tests;

public class FaceTests
{
    [Fact]
    public void Constructor_CreatesAllStickersWithSameColor()
    {
        var face = new Face(Color.Green);
        
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                face[row, col].Should().Be(Color.Green);
            }
        }
    }

    [Fact]
    public void RotateClockwise_MovesStickersCorrectly()
    {
        var face = new Face(Color.White);
        face[0, 0] = Color.White;
        face[0, 1] = Color.Yellow;
        face[0, 2] = Color.Green;
        face[1, 0] = Color.Blue;
        face[1, 1] = Color.Red;
        face[1, 2] = Color.Orange;
        face[2, 0] = Color.White;
        face[2, 1] = Color.Yellow;
        face[2, 2] = Color.Green;
        
        face.RotateClockwise();
        
        face[0, 0].Should().Be(Color.White);
        face[0, 1].Should().Be(Color.Blue);
        face[0, 2].Should().Be(Color.White);
        face[1, 1].Should().Be(Color.Red);
        face[2, 2].Should().Be(Color.Green);
    }

    [Fact]
    public void RotateClockwise_FourTimes_ReturnsToOriginal()
    {
        var face = new Face(Color.Green);
        face[0, 0] = Color.White;
        face[0, 2] = Color.Red;
        face[2, 0] = Color.Blue;
        face[2, 2] = Color.Orange;
        
        var originalCorners = new[] { face[0, 0], face[0, 2], face[2, 0], face[2, 2] };
        
        face.RotateClockwise();
        face.RotateClockwise();
        face.RotateClockwise();
        face.RotateClockwise();
        
        face[0, 0].Should().Be(originalCorners[0]);
        face[0, 2].Should().Be(originalCorners[1]);
        face[2, 0].Should().Be(originalCorners[2]);
        face[2, 2].Should().Be(originalCorners[3]);
    }

    [Fact]
    public void RotateClockwise_ThenCounterClockwise_ReturnsToOriginal()
    {
        var face = new Face(Color.Green);
        face[0, 0] = Color.White;
        face[0, 2] = Color.Red;
        
        face.RotateClockwise();
        face.RotateCounterClockwise();
        
        face[0, 0].Should().Be(Color.White);
        face[0, 2].Should().Be(Color.Red);
    }

    [Fact]
    public void GetRow_ReturnsCorrectStickers()
    {
        var face = new Face(Color.White);
        face[1, 0] = Color.Red;
        face[1, 1] = Color.Green;
        face[1, 2] = Color.Blue;
        
        var row = face.GetRow(1);
        
        row.Should().BeEquivalentTo(new[] { Color.Red, Color.Green, Color.Blue });
    }

    [Fact]
    public void GetColumn_ReturnsCorrectStickers()
    {
        var face = new Face(Color.White);
        face[0, 2] = Color.Red;
        face[1, 2] = Color.Green;
        face[2, 2] = Color.Blue;
        
        var col = face.GetColumn(2);
        
        col.Should().BeEquivalentTo(new[] { Color.Red, Color.Green, Color.Blue });
    }
}
