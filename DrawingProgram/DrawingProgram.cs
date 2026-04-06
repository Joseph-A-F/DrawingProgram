
using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;

using SDL3;

namespace DrawingProgram;



// Should make it white by default for now 
class Canvas
{
    private Vector2 frame_position = new Vector2(0, 0);
    private double frame_scale = 1.0f;
    private nint texture_ptr;
    private int canvas_width;
    private int canvas_height;

    public Canvas(nint renderer, int width = 1400)
    {
        this.canvas_width = width;
        this.canvas_height = width;

        texture_ptr = SDL.CreateTexture(renderer, SDL.PixelFormat.RGBA8888, SDL.TextureAccess.Target, width, width);

        if (texture_ptr == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to create SDL texture: {SDL.GetError()}");
        }

        System.Console.WriteLine("Filling Canvas..");

        SDL.SetRenderTarget(renderer, texture_ptr);
        SDL.SetRenderDrawColor(renderer, 255, 255, 255, 255);
        SDL.RenderClear(renderer);
        SDL.SetRenderTarget(renderer, nint.Zero);
    }

    public Vector2 WindowToCanvas(Vector2 windowPos)
    {
        float scale = (float)Math.Pow(Math.E, -1 * frame_scale);
        float canvasX = (windowPos.X - frame_position.X) / scale;
        float canvasY = (windowPos.Y - frame_position.Y) / scale;
        return new Vector2(canvasX, canvasY);
    }

    public void BakeStroke(nint renderer, List<Stroke.Point> points, Color color, float maxThickness)
    {
        if (points.Count < 2) return;

        SDL.SetRenderTarget(renderer, texture_ptr);
        SDL.SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);

        for (int i = 0; i < points.Count - 1; i++)
        {
            var p1 = points[i];
            var p2 = points[i + 1];

            Vector2 curve_point_1 = WindowToCanvas(p1.position);
            Vector2 curve_point_2 = WindowToCanvas(p2.position);

            float scale = (float)Math.Pow(Math.E, -1 * frame_scale);

            float thickness1 = (maxThickness * (float)p1.pressure) / scale;
            float thickness2 = (maxThickness * (float)p2.pressure) / scale;

            float delta_x = curve_point_2.X - curve_point_1.X;
            float delta_y = curve_point_2.Y - curve_point_1.Y;
            float distance = (float)Math.Sqrt(delta_x * delta_x + delta_y * delta_y);

            int steps = Math.Max(1, (int)(distance * 2)); // Draw every half pixel for a very solid line

            for (int step = 0; step <= steps; step++)
            {
                float time = (float)step / steps;
                float currentX = curve_point_1.X + delta_x * time;
                float currentY = curve_point_1.Y + delta_y * time;
                float currentThickness = thickness1 + (thickness2 - thickness1) * time;

                if (currentThickness > 1.0f)
                {
                    var rect = new SDL.FRect
                    {
                        X = currentX - currentThickness / 2,
                        Y = currentY - currentThickness / 2,
                        W = currentThickness,
                        H = currentThickness
                    };
                    SDL.RenderFillRect(renderer, ref rect);
                }
            }
        }

        SDL.SetRenderTarget(renderer, nint.Zero);
    }

    public void FrameMove(float x, float y)
    {

        // Apply Motion 
        System.Console.WriteLine("frame move" + x + " " + y);
        frame_position += new Vector2((float)(Math.Pow(Math.E, -1 * frame_scale) * x), (float)(Math.Pow(Math.E, -1 * frame_scale) * y));
    }

    public void FrameZoom(int integerY)
    {
        double scale_factor = -((float)integerY * 0.2);
        System.Console.WriteLine(scale_factor);
        frame_scale += scale_factor;
    }

    public void Draw(nint renderer)
    {

        var destination_rect = new SDL.FRect
        {
            X = 0 + frame_position.X,
            Y = 0 + frame_position.Y,
            //Transient Number
            W = (float)(1400 * Math.Pow(Math.E, -1 * frame_scale)),
            H = (float)(1400 * Math.Pow(Math.E, -1 * frame_scale))
        };

        SDL.RenderTexture(renderer, texture_ptr, (nint)null, destination_rect);
    }
    ~Canvas()
    {
        SDL.DestroyTexture(texture_ptr);
    }

}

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

class Pen
{
    private Color color = Color.Black;
    private Stroke stroke = new Stroke();
    private float maxThickness = 10.0f;

    public void Down(Canvas canvas, SDL.PenAxisEvent pAxis)
    {
        stroke.Push(pAxis);
    }

    public void Up(nint renderer, Canvas canvas, SDL.PenAxisEvent pAxis)
    {
        stroke.Push(pAxis);
        var stroke_data = stroke.Pop();
        canvas.BakeStroke(renderer, stroke_data, color, maxThickness);
    }

    public void Render(nint renderer)
    {
        var points = stroke.Points;
        if (points.Count < 2) return;

        SDL.SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);

        for (int i = 0; i < points.Count - 1; i++)
        {
            var p1 = points[i];
            var p2 = points[i + 1];

            SDL.RenderLine(renderer, p1.position.X, p1.position.Y, p2.position.X, p2.position.Y);

            float thickness = maxThickness * (float)p2.pressure;
            if (thickness > 1.0f)
            {
                var rect = new SDL.FRect
                {
                    X = p2.position.X - thickness / 2,
                    Y = p2.position.Y - thickness / 2,
                    W = thickness,
                    H = thickness
                };
                SDL.RenderFillRect(renderer, ref rect);
            }
        }
    }
}


/**
perhaps last open file is persistent 
 

start 
Checks to see if config has last opened file 
opens it 
when closes saves a version 
leaves 

*/

class DrawingProgram
{
    private static bool running = true;
    private nint window;
    private nint renderer;


    private Canvas canvas;
    private Pen pen;


    public void Start()
    {
        SDLWindowConfigurationHelper.LoadWindowConfiguration(out nint window, out nint renderer);

        this.window = window;
        this.renderer = renderer;

        this.canvas = new Canvas(renderer, 1400);
        this.pen = new Pen();

        while (running)
        {
            Loop(renderer);
        }
        SDLWindowConfigurationHelper.SaveWindowConfiguration(window);
    }

    private void Loop(nint renderer)
    {
        while (SDL.PollEvent(out var sdl_event))
        {

            uint type = sdl_event.Type;
            if (type == (uint)SDL.EventType.Quit)
            {
                running = false;
            }
            if (type == (uint)SDL.EventType.Terminating)
            {
                SDLWindowConfigurationHelper.SaveWindowConfiguration(window);
                running = false;
            }

            // Pen Up
            if (type == (uint)SDL.EventType.PenUp)
            {
                this.pen.Up(renderer, canvas, sdl_event.PAxis);
            }

            // Pen Pressure 
            SDL.PenAxis axis = sdl_event.PAxis.Axis;
            if (type == (uint)SDL.EventType.PenAxis && axis == SDL.PenAxis.Pressure)
            {
                this.pen.Down(canvas, sdl_event.PAxis);
            }


            if (type == (uint)SDL.EventType.MouseWheel)
            {
                this.canvas.FrameZoom(sdl_event.Wheel.IntegerY);
                SDL.GetMouseState(out float mouse_x, out float mouse_y);
                SDL.GetWindowSize(window, out var window_width, out var window_height);
                float x = window_width / 2 - mouse_x;
                float y = window_height / 2 - mouse_y;
                System.Console.WriteLine($"{x} {y}");
                this.canvas.FrameMove(x / 30, y / 30);
            }

            // Middle mouse hold to drag           
            if (type == (uint)SDL.EventType.MouseMotion && (SDL.GetMouseState(out _, out _) & SDL.MouseButtonFlags.Middle) != 0)
            {
                System.Console.WriteLine("Drag");
                this.canvas.FrameMove(sdl_event.Motion.XRel, sdl_event.Motion.YRel);
            }

        }

        SDL.SetRenderDrawColor(renderer, 255 / 2, 255 / 2, 255 / 2, 255);
        SDL.RenderClear(renderer);
        {
            canvas.Draw(renderer);
            pen.Render(renderer);
        }
        SDL.RenderPresent(renderer);
    }
}