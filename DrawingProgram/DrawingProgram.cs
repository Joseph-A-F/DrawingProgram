
using System.Drawing;
using System.Numerics;
using PenTest;
using SDL3;

namespace DrawingProgram;

class Canvas
{
    private Vector2 frame_position;
    private double frame_scale;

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
}

class Pen
{
    private Stroke stroke;

    public void Draw(Canvas canvas, SDL.PenAxisEvent pAxis)
    {
        System.Console.WriteLine(pAxis.X + " " + pAxis.Y + " " + pAxis.Value);
    }
}


class DrawingProgram
{
    private static bool running = true;
    private nint window;
    private nint renderer;


    private Color color;
    private Canvas canvas;
    private Pen pen;


    public void Start()
    {
        SDLWindowConfigurationHelper.LoadWindowConfiguration(out nint window, out nint renderer);

        this.window = window;
        this.renderer = renderer;

        this.canvas = new Canvas();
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
            if (sdl_event.Type == (uint)SDL.EventType.Quit)
            {
                running = false;
            }
            if (sdl_event.Type == (uint)SDL.EventType.PenAxis && sdl_event.PAxis.Axis == SDL.PenAxis.Pressure)
            {
                this.pen.Draw(canvas, sdl_event.PAxis);
            }
        }

        SDL.SetRenderDrawColor(renderer, 255 / 2, 255 / 2, 255 / 2, 255);
        SDL.RenderClear(renderer);

        SDL.RenderPresent(renderer);
    }
}