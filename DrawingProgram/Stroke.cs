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
        Point point = new Point
        {
            position = new Vector2(pAxis.X, pAxis.Y)
        };
        if (pAxis.Axis == SDL.PenAxis.Pressure)
        {
            point.pressure = pAxis.Value;
        }
        points.Add(point);
    }

    public void Push(SDL.PenMotionEvent penMotion)
    {
        Point point = new Point
        {
            position = new Vector2(penMotion.X, penMotion.Y)
        };
        points.Add(point);
    }

    public void Push(SDL.MouseMotionEvent motion)
    {
        Point point = new Point
        {
            position = new Vector2(motion.X, motion.Y)
        };
        points.Add(point);
    }
    public List<Point> Pop()
    {

        this.Imputate();
        List<Point> answer = new List<Point>(points);
        points.Clear();
        return answer;
    }

    private void Imputate()
    {
        // If a series of points has a null or 0 pressure,
        // and it's not the first point, get the last point that had pressure data,
        // and get the next point later down the chain that had pressure data
        // and interpolate the pressure for the points in between
        for (int i = 0; i < points.Count; i++)
        {
            int first_pressure_index = i - 1;
            int last_pressure_index = i;

            double first_pressure_value = 0;
            double last_pressure_value = 0;

            if (points[i].pressure == 0 && first_pressure_index >= 0)
            {
                System.Console.WriteLine("Imputating pressure" + i);
                while (points[last_pressure_index].pressure == 0 && last_pressure_index < points.Count - 1)
                {
                    last_pressure_index++;
                }

                first_pressure_value = points[first_pressure_index].pressure;
                last_pressure_value = points[last_pressure_index].pressure;

                for (int j = first_pressure_index + 1; j < last_pressure_index; j++)
                {
                    Point new_point = new Point
                    {
                        pressure = first_pressure_value + (last_pressure_value - first_pressure_value) * (j - first_pressure_index) / (last_pressure_index - first_pressure_index),
                        position = points[j].position
                    };
                    points[j] = new_point;
                }
            }
            else if (points[i].pressure == 0 && first_pressure_index == 0)
            {
                Point new_point = new Point();
                new_point.pressure = 0.0;
                new_point.position = points[i].position;
                points[i] = new_point;
            }
        }
    }

}
