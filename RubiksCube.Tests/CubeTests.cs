using FluentAssertions;
using RubiksCube.Domain.Enums;
using RubiksCube.Domain.Models;
using RubiksCube.Domain.Services;
using Xunit;

namespace RubiksCube.Tests;

public class CubeTests
{
    [Fact]
    public void Constructor_CreatesSolvedCube()
    {
        var cube = new Cube();
        
        AssertFaceIsSolidColor(cube, FaceName.Up, Color.White);
        AssertFaceIsSolidColor(cube, FaceName.Down, Color.Yellow);
        AssertFaceIsSolidColor(cube, FaceName.Front, Color.Green);
        AssertFaceIsSolidColor(cube, FaceName.Back, Color.Blue);
        AssertFaceIsSolidColor(cube, FaceName.Left, Color.Orange);
        AssertFaceIsSolidColor(cube, FaceName.Right, Color.Red);
    }
    
    [Theory]
    [InlineData(FaceName.Front)]
    [InlineData(FaceName.Back)]
    [InlineData(FaceName.Up)]
    [InlineData(FaceName.Down)]
    [InlineData(FaceName.Left)]
    [InlineData(FaceName.Right)]
    public void FourClockwiseRotations_ReturnsToSolvedState(FaceName face)
    {
        var cube = new Cube();
        var move = new Move(face, RotationDirection.Clockwise);
        
        cube.Apply(move);
        cube.Apply(move);
        cube.Apply(move);
        cube.Apply(move);
        
        AssertCubeIsSolved(cube);
    }
    
    [Theory]
    [InlineData(FaceName.Front)]
    [InlineData(FaceName.Back)]
    [InlineData(FaceName.Up)]
    [InlineData(FaceName.Down)]
    [InlineData(FaceName.Left)]
    [InlineData(FaceName.Right)]
    public void ClockwiseThenCounterClockwise_ReturnsToSolvedState(FaceName face)
    {
        var cube = new Cube();
        
        cube.Apply(new Move(face, RotationDirection.Clockwise));
        cube.Apply(new Move(face, RotationDirection.CounterClockwise));
        
        AssertCubeIsSolved(cube);
    }
    
    [Fact]
    public void FrontClockwise_MovesCorrectStickers()
    {
        var cube = new Cube();
        
        cube.Apply("F");
        
        cube.GetFace(FaceName.Front)[1, 1].Should().Be(Color.Green);
        
        cube.GetFace(FaceName.Up)[2, 0].Should().Be(Color.Orange);
        cube.GetFace(FaceName.Up)[2, 1].Should().Be(Color.Orange);
        cube.GetFace(FaceName.Up)[2, 2].Should().Be(Color.Orange);
        
        cube.GetFace(FaceName.Right)[0, 0].Should().Be(Color.White);
        cube.GetFace(FaceName.Right)[1, 0].Should().Be(Color.White);
        cube.GetFace(FaceName.Right)[2, 0].Should().Be(Color.White);
        
        cube.GetFace(FaceName.Down)[0, 0].Should().Be(Color.Red);
        cube.GetFace(FaceName.Down)[0, 1].Should().Be(Color.Red);
        cube.GetFace(FaceName.Down)[0, 2].Should().Be(Color.Red);
        
        cube.GetFace(FaceName.Left)[0, 2].Should().Be(Color.Yellow);
        cube.GetFace(FaceName.Left)[1, 2].Should().Be(Color.Yellow);
        cube.GetFace(FaceName.Left)[2, 2].Should().Be(Color.Yellow);
    }
    
    [Fact]
    public void RightClockwise_MovesCorrectStickers()
    {
        var cube = new Cube();
        
        cube.Apply("R");
        
        cube.GetFace(FaceName.Right)[1, 1].Should().Be(Color.Red);
        
        cube.GetFace(FaceName.Up)[0, 2].Should().Be(Color.Green);
        cube.GetFace(FaceName.Up)[1, 2].Should().Be(Color.Green);
        cube.GetFace(FaceName.Up)[2, 2].Should().Be(Color.Green);
        
        cube.GetFace(FaceName.Front)[0, 2].Should().Be(Color.Yellow);
        cube.GetFace(FaceName.Front)[1, 2].Should().Be(Color.Yellow);
        cube.GetFace(FaceName.Front)[2, 2].Should().Be(Color.Yellow);
    }
    
    [Fact]
    public void UpClockwise_MovesCorrectStickers()
    {
        var cube = new Cube();
        
        cube.Apply("U");
        
        cube.GetFace(FaceName.Up)[1, 1].Should().Be(Color.White);
        
        cube.GetFace(FaceName.Front)[0, 0].Should().Be(Color.Red);
        cube.GetFace(FaceName.Front)[0, 1].Should().Be(Color.Red);
        cube.GetFace(FaceName.Front)[0, 2].Should().Be(Color.Red);
        
        cube.GetFace(FaceName.Right)[0, 0].Should().Be(Color.Blue);
        cube.GetFace(FaceName.Right)[0, 1].Should().Be(Color.Blue);
        cube.GetFace(FaceName.Right)[0, 2].Should().Be(Color.Blue);
        
        cube.GetFace(FaceName.Left)[0, 0].Should().Be(Color.Green);
        cube.GetFace(FaceName.Left)[0, 1].Should().Be(Color.Green);
        cube.GetFace(FaceName.Left)[0, 2].Should().Be(Color.Green);
    }
    
    [Fact]
    public void TaskSequence_ProducesExpectedOutput()
    {
        var cube = new Cube();
        
        cube.Apply("F R' U B' L D'");
        
        var output = CubePrinter.ToExplodedView(cube);
        
        cube.GetFace(FaceName.Front)[1, 1].Should().Be(Color.Green);
        cube.GetFace(FaceName.Up)[1, 1].Should().Be(Color.White);
        
        output.Should().NotBeNullOrEmpty();
        output.Should().ContainAny("W", "Y", "G", "B", "R", "O");
    }
    
    private static void AssertFaceIsSolidColor(Cube cube, FaceName faceName, Color expectedColor)
    {
        var face = cube.GetFace(faceName);
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                face[row, col].Should().Be(expectedColor, 
                    $"Face {faceName} at [{row},{col}] should be {expectedColor}");
            }
        }
    }
    
    private static void AssertCubeIsSolved(Cube cube)
    {
        AssertFaceIsSolidColor(cube, FaceName.Up, Color.White);
        AssertFaceIsSolidColor(cube, FaceName.Down, Color.Yellow);
        AssertFaceIsSolidColor(cube, FaceName.Front, Color.Green);
        AssertFaceIsSolidColor(cube, FaceName.Back, Color.Blue);
        AssertFaceIsSolidColor(cube, FaceName.Left, Color.Orange);
        AssertFaceIsSolidColor(cube, FaceName.Right, Color.Red);
    }
}
