using RubiksCube.Domain.Enums;

namespace RubiksCube.Domain.Models;

public class Cube
{
    private readonly Dictionary<FaceName, Face> _faces;

    public Cube()
    {
        _faces = new Dictionary<FaceName, Face>
        {
            [FaceName.Up] = new Face(Color.White),
            [FaceName.Down] = new Face(Color.Yellow),
            [FaceName.Front] = new Face(Color.Green),
            [FaceName.Back] = new Face(Color.Blue),
            [FaceName.Left] = new Face(Color.Orange),
            [FaceName.Right] = new Face(Color.Red)
        };
    }

    public Face GetFace(FaceName faceName) => _faces[faceName];

    public void Apply(Move move)
    {
        if (move.Direction == RotationDirection.Clockwise)
            RotateClockwise(move.Face);
        else
            RotateCounterClockwise(move.Face);
    }

    public void Apply(IEnumerable<Move> moves)
    {
        foreach (var move in moves)
            Apply(move);
    }

    public void Apply(string notation)
    {
        Apply(Move.ParseSequence(notation));
    }

    private void RotateClockwise(FaceName face)
    {
        _faces[face].RotateClockwise();
        RotateRingClockwise(face);
    }

    private void RotateCounterClockwise(FaceName face)
    {
        _faces[face].RotateCounterClockwise();
        RotateRingCounterClockwise(face);
    }

    private void RotateRingClockwise(FaceName face)
    {
        switch (face)
        {
            case FaceName.Front: RotateFrontRingClockwise(); break;
            case FaceName.Back: RotateBackRingClockwise(); break;
            case FaceName.Up: RotateUpRingClockwise(); break;
            case FaceName.Down: RotateDownRingClockwise(); break;
            case FaceName.Left: RotateLeftRingClockwise(); break;
            case FaceName.Right: RotateRightRingClockwise(); break;
        }
    }

    private void RotateRingCounterClockwise(FaceName face)
    {
        // CCW = 3x CW
        RotateRingClockwise(face);
        RotateRingClockwise(face);
        RotateRingClockwise(face);
    }

    private void RotateFrontRingClockwise()
    {
        var up = _faces[FaceName.Up];
        var right = _faces[FaceName.Right];
        var down = _faces[FaceName.Down];
        var left = _faces[FaceName.Left];

        var temp = up.GetRow(2);
        var leftCol = left.GetColumn(2);
        up.SetRow(2, [leftCol[2], leftCol[1], leftCol[0]]);

        var downRow = down.GetRow(0);
        left.SetColumn(2, [downRow[2], downRow[1], downRow[0]]);

        down.SetRow(0, right.GetColumn(0));
        right.SetColumn(0, temp);
    }

    private void RotateBackRingClockwise()
    {
        var up = _faces[FaceName.Up];
        var right = _faces[FaceName.Right];
        var down = _faces[FaceName.Down];
        var left = _faces[FaceName.Left];

        var temp = up.GetRow(0);
        var rightCol = right.GetColumn(2);
        up.SetRow(0, [rightCol[2], rightCol[1], rightCol[0]]);

        right.SetColumn(2, down.GetRow(2));

        var leftCol = left.GetColumn(0);
        down.SetRow(2, [leftCol[2], leftCol[1], leftCol[0]]);

        left.SetColumn(0, temp);
    }

    private void RotateUpRingClockwise()
    {
        var front = _faces[FaceName.Front];
        var right = _faces[FaceName.Right];
        var back = _faces[FaceName.Back];
        var left = _faces[FaceName.Left];

        var temp = back.GetRow(0);
        var leftRow = left.GetRow(0);
        back.SetRow(0, [leftRow[2], leftRow[1], leftRow[0]]);

        left.SetRow(0, front.GetRow(0));
        front.SetRow(0, right.GetRow(0));
        right.SetRow(0, [temp[2], temp[1], temp[0]]);
    }

    private void RotateDownRingClockwise()
    {
        var front = _faces[FaceName.Front];
        var right = _faces[FaceName.Right];
        var back = _faces[FaceName.Back];
        var left = _faces[FaceName.Left];

        var temp = front.GetRow(2);
        front.SetRow(2, left.GetRow(2));

        var backRow = back.GetRow(2);
        left.SetRow(2, [backRow[2], backRow[1], backRow[0]]);

        var rightRow = right.GetRow(2);
        back.SetRow(2, [rightRow[2], rightRow[1], rightRow[0]]);

        right.SetRow(2, temp);
    }

    private void RotateLeftRingClockwise()
    {
        var up = _faces[FaceName.Up];
        var front = _faces[FaceName.Front];
        var down = _faces[FaceName.Down];
        var back = _faces[FaceName.Back];

        var temp = up.GetColumn(0);
        var backCol = back.GetColumn(2);
        up.SetColumn(0, [backCol[2], backCol[1], backCol[0]]);

        var downCol = down.GetColumn(0);
        back.SetColumn(2, [downCol[2], downCol[1], downCol[0]]);

        down.SetColumn(0, front.GetColumn(0));
        front.SetColumn(0, temp);
    }

    private void RotateRightRingClockwise()
    {
        var up = _faces[FaceName.Up];
        var front = _faces[FaceName.Front];
        var down = _faces[FaceName.Down];
        var back = _faces[FaceName.Back];

        var temp = up.GetColumn(2);
        up.SetColumn(2, front.GetColumn(2));
        front.SetColumn(2, down.GetColumn(2));

        var backCol = back.GetColumn(0);
        down.SetColumn(2, [backCol[2], backCol[1], backCol[0]]);

        back.SetColumn(0, [temp[2], temp[1], temp[0]]);
    }
}
