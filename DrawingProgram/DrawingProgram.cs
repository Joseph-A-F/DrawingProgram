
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
    private nint surface_ptr;
    private SDL.Surface surface;
    private nint texture_ptr;
    private int width;
    private int height;

    public Canvas(nint renderer, int width = 1400)
    {
        this.width = width;
        this.height = width;

        surface_ptr = SDL.CreateSurface(width, width, SDL.PixelFormat.RGBA8888);

        if (surface_ptr == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to create SDL surface: {SDL.GetError()}");
        }

        nint pixelFormatDetailsPtr = SDL.GetPixelFormatDetails(SDL.PixelFormat.RGBA8888);
        if (pixelFormatDetailsPtr == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to get pixel format details: {SDL.GetError()}");
        }

        System.Console.WriteLine("Filling Canvas..");

        SDL.FillSurfaceRect(surface_ptr, nint.Zero, SDL.MapRGBA(pixelFormatDetailsPtr, nint.Zero, 255, 255, 255, 255));
        texture_ptr = SDL.CreateTextureFromSurface(renderer, surface_ptr);

    }

    public void FrameMove(float x, float y)
    {
        System.Console.WriteLine("frame move" + x + " " + y);
        frame_position += new Vector2((float)(frame_scale * x), (float)(frame_scale * y));
    }

    public void FrameZoom(int integerY)
    {
        double scale_fractor = -((float)integerY * 0.2);
        System.Console.WriteLine(scale_fractor);
        frame_scale += scale_fractor;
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
        SDL.DestroySurface(surface_ptr);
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

    private Color color;
    private Stroke stroke = new Stroke();


    public void Down(Canvas canvas, SDL.PenAxisEvent pAxis)
    {
        System.Console.WriteLine(pAxis.X.ToString("0.##") + " " + pAxis.Y.ToString("0.##") + " Pen Pressure: " + pAxis.Value.ToString("0.##"));
        stroke.Push(pAxis);
    }

    public void Up(Canvas canvas, SDL.PenAxisEvent pAxis)
    {
        var stroke_data = stroke.Pop();
        // foreach (var point in stroke_data)
        // {
        //     System.Console.Write(point.pressure + " ");
        // }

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

            // Pen Up
            if (type == (uint)SDL.EventType.PenUp)
            {
                this.pen.Up(canvas, sdl_event.PAxis);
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
        }

        SDL.SetRenderDrawColor(renderer, 255 / 2, 255 / 2, 255 / 2, 255);
        SDL.RenderClear(renderer);
        {
            canvas.Draw(renderer);
        }
        SDL.RenderPresent(renderer);
    }
}