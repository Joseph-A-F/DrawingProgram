using System.Numerics;

using SDL3;

namespace DrawingProgram;

// temp class for curve. curve to canvas wipes data  
class Stroke
{
    public struct Point
    {
        public Vector2 position;
        public double pressure;
    }
    private List<Point> points = new List<Point>();

    public IReadOnlyList<Point> Points => points;

    public void Push(SDL.PenAxisEvent pAxis)
    {
        Point point = new Point();
        point.position = new Vector2(pAxis.X, pAxis.Y);
        point.pressure = pAxis.Value;
        points.Add(point);
    }

    public List<Point> Pop()
    {
        List<Point> answer = new List<Point>(points);
        points.Clear();
        return answer;
    }
}
