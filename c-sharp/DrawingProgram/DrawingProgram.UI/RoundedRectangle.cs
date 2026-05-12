using System.Collections;
using System.Numerics;

namespace DrawingProgram.UI;

public class RoundedRectangle : IEnumerable<Vector2>
{

    public float X { get; set; } = 10;
    public float Y { get; set; } = 10;
    public float Width { get; set; } = 10;
    public float Height { get; set; } = 10;
    public float Radius { get; set; } = 10;

    private List<Vector2> points;

    public RoundedRectangle(float x, float y, float width, float height, float radius)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Radius = radius;
        Calculate(10);
    }

    public List<Vector2> Calculate(int resolution)
    {
        List<Vector2> points = new List<Vector2>();
        List<Vector2> circle_corner_points = new List<Vector2>();
        var max_radius = 0;
        if (Width < Height)
        {
            max_radius = (int)(Width / 2);
        }
        else
        {
            max_radius = (int)(Height / 2);
        }
        for (int x_point = 0; x_point < max_radius; x_point += 10)
        {
            var y_point = Math.Sqrt(Math.Pow(max_radius, 2) - Math.Pow(x_point, 2));
            circle_corner_points.Add(new Vector2(x_point, (float)y_point));
        }
        // 1. TOP-RIGHT
        for (int i = 0; i < circle_corner_points.Count; i++)
        {
            points.Add(new Vector2(
                circle_corner_points[i].X + X + Width,
                -circle_corner_points[i].Y + Y));
        }

        // 2. BOTTOM-RIGHT
        for (int i = 0; i < circle_corner_points.Count; i++)
        {
            points.Add(new Vector2(
                circle_corner_points[i].X + X + Width,
                circle_corner_points[i].Y + Y + Height));
        }

        // 3. BOTTOM-LEFT
        for (int i = 0; i < circle_corner_points.Count; i++)
        {
            points.Add(new Vector2(
                -circle_corner_points[i].X + X,
                circle_corner_points[i].Y + Y + Height));
        }

        // 4. TOP-LEFT
        for (int i = 0; i < circle_corner_points.Count; i++)
        {
            points.Add(new Vector2(
                -circle_corner_points[i].X + X,
                -circle_corner_points[i].Y + Y));
        }
        this.points = points;
        return points;
    }

    public IEnumerator GetEnumerator()
    {
        return points.GetEnumerator();
    }

    IEnumerator<Vector2> IEnumerable<Vector2>.GetEnumerator()
    {
        return (IEnumerator<Vector2>)GetEnumerator();
    }
}
