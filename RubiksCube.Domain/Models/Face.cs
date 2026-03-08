using RubiksCube.Domain.Enums;

namespace RubiksCube.Domain.Models;

public class Face
{
    private readonly Color[,] _stickers = new Color[3, 3];

    public Face(Color color)
    {
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                _stickers[row, col] = color;
            }
        }
    }

    public Color this[int row, int col]
    {
        get => _stickers[row, col];
        set => _stickers[row, col] = value;
    }

    public void RotateClockwise()
    {
        var temp = new Color[3, 3];
        
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                temp[col, 2 - row] = _stickers[row, col];
            }
        }

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                _stickers[row, col] = temp[row, col];
            }
        }
    }

    public void RotateCounterClockwise()
    {
        var temp = new Color[3, 3];
        
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                temp[2 - col, row] = _stickers[row, col];
            }
        }

        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                _stickers[row, col] = temp[row, col];
            }
        }
    }

    public Color[] GetRow(int rowIndex)
    {
        return [_stickers[rowIndex, 0], _stickers[rowIndex, 1], _stickers[rowIndex, 2]];
    }

    public void SetRow(int rowIndex, Color[] colors)
    {
        _stickers[rowIndex, 0] = colors[0];
        _stickers[rowIndex, 1] = colors[1];
        _stickers[rowIndex, 2] = colors[2];
    }

    public Color[] GetColumn(int colIndex)
    {
        return [_stickers[0, colIndex], _stickers[1, colIndex], _stickers[2, colIndex]];
    }

    public void SetColumn(int colIndex, Color[] colors)
    {
        _stickers[0, colIndex] = colors[0];
        _stickers[1, colIndex] = colors[1];
        _stickers[2, colIndex] = colors[2];
    }

    public Face Clone()
    {
        var clone = new Face(_stickers[0, 0]);
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 3; col++)
            {
                clone[row, col] = _stickers[row, col];
            }
        }
        return clone;
    }
}
