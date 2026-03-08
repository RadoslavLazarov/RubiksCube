using System.Text;
using RubiksCube.Domain.Enums;
using RubiksCube.Domain.Models;

namespace RubiksCube.Domain.Services;

public static class CubePrinter
{
    public static string ToExplodedView(Cube cube)
    {
        var sb = new StringBuilder();
        
        var up = cube.GetFace(FaceName.Up);
        var down = cube.GetFace(FaceName.Down);
        var front = cube.GetFace(FaceName.Front);
        var back = cube.GetFace(FaceName.Back);
        var left = cube.GetFace(FaceName.Left);
        var right = cube.GetFace(FaceName.Right);
        
        const string indent = "       ";
        
        for (int row = 0; row < 3; row++)
        {
            sb.Append(indent);
            sb.Append(ColorToChar(up[row, 0]));
            sb.Append(' ');
            sb.Append(ColorToChar(up[row, 1]));
            sb.Append(' ');
            sb.Append(ColorToChar(up[row, 2]));
            sb.AppendLine();
        }
        
        for (int row = 0; row < 3; row++)
        {
            sb.Append(ColorToChar(left[row, 0]));
            sb.Append(' ');
            sb.Append(ColorToChar(left[row, 1]));
            sb.Append(' ');
            sb.Append(ColorToChar(left[row, 2]));
            sb.Append(' ');
            
            sb.Append(ColorToChar(front[row, 0]));
            sb.Append(' ');
            sb.Append(ColorToChar(front[row, 1]));
            sb.Append(' ');
            sb.Append(ColorToChar(front[row, 2]));
            sb.Append(' ');
            
            sb.Append(ColorToChar(right[row, 0]));
            sb.Append(' ');
            sb.Append(ColorToChar(right[row, 1]));
            sb.Append(' ');
            sb.Append(ColorToChar(right[row, 2]));
            sb.Append(' ');
            
            sb.Append(ColorToChar(back[row, 0]));
            sb.Append(' ');
            sb.Append(ColorToChar(back[row, 1]));
            sb.Append(' ');
            sb.Append(ColorToChar(back[row, 2]));
            sb.AppendLine();
        }
        
        for (int row = 0; row < 3; row++)
        {
            sb.Append(indent);
            sb.Append(ColorToChar(down[row, 0]));
            sb.Append(' ');
            sb.Append(ColorToChar(down[row, 1]));
            sb.Append(' ');
            sb.Append(ColorToChar(down[row, 2]));
            sb.AppendLine();
        }
        
        return sb.ToString();
    }

    public static string ToLabeledView(Cube cube)
    {
        var sb = new StringBuilder();
        
        foreach (FaceName faceName in Enum.GetValues<FaceName>())
        {
            sb.AppendLine($"=== {faceName} ===");
            var face = cube.GetFace(faceName);
            
            for (int row = 0; row < 3; row++)
            {
                sb.Append(ColorToChar(face[row, 0]));
                sb.Append(' ');
                sb.Append(ColorToChar(face[row, 1]));
                sb.Append(' ');
                sb.Append(ColorToChar(face[row, 2]));
                sb.AppendLine();
            }
            sb.AppendLine();
        }
        
        return sb.ToString();
    }

    public static char ColorToChar(Color color)
    {
        return color switch
        {
            Color.White => 'W',
            Color.Yellow => 'Y',
            Color.Green => 'G',
            Color.Blue => 'B',
            Color.Red => 'R',
            Color.Orange => 'O',
            _ => '?'
        };
    }

    public static string ColorToName(Color color) => color.ToString();
}
