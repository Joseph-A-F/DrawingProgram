using System.Runtime.InteropServices;

using SDL3;

namespace DrawingProgram;


/**
perhaps last open file is persistent 
 

start 
Checks to see if config has last opened file 
opens it 
when closes saves a version 
leaves 

*/


/**
I want to refactor the Canvas Class as preparation for creating a Project Class in the future that holds multiple Canvas layers.

Step: refactor Canvas so that it's made up of a grid of Chunk classes in a dictionary with the key being position 
the chunk class would be in charge of drawing itself and holding the texture for SDL drawing
The role of Canvas would change to holding these chunks and saving and loading the project file

Step: Refactor pen.RenderStroke so that it first draws to a temperary texture first created in the function, 
then it sends the temp texture and where it should go to the Canvas via a function Canvas.Paste() 
Step: Canvas.Paste()

Gets the temporary texture and the position where it should be pasted. 
Determine the Chunks that overlap the texture's area and initialize the chunks if they don't exist 
for each chunk: draw the temp stroke to them 

Step: For now, Give Pen an Eraser mode that changes the color to a secondary color member which is alpha 0
mode should toggle with the keybind B 

Step: 
Canvas Saving and loading should be organized like this: 

the project file should be a folder, the folder contains the one layer folder that has a json file with the position information for each chunk and the png images that make up each chunk layer 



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

            // Mouse drawing simulation (Full pressure)
            if (type == (uint)SDL.EventType.MouseButtonDown && sdl_event.Button.Button == (byte)SDL.MouseButtonFlags.Left && sdl_event.PAxis.Value == 0)
            {
                var pAxis = new SDL.PenAxisEvent
                {
                    X = sdl_event.Button.X,
                    Y = sdl_event.Button.Y,
                    Value = 1.0f,
                    Axis = SDL.PenAxis.Pressure
                };
                this.pen.Down(canvas, pAxis);
            }

            if (type == (uint)SDL.EventType.MouseMotion && (SDL.GetMouseState(out _, out _) & SDL.MouseButtonFlags.Left) != 0 && sdl_event.PAxis.PenState != SDL.PenInputFlags.Down)
            {
                var pAxis = new SDL.PenAxisEvent
                {
                    X = sdl_event.Motion.X,
                    Y = sdl_event.Motion.Y,
                    Value = 1.0f,
                    Axis = SDL.PenAxis.Pressure
                };
                this.pen.Down(canvas, pAxis);
            }

            if (type == (uint)SDL.EventType.MouseButtonUp && sdl_event.Button.Button == (byte)SDL.MouseButtonFlags.Left)
            {
                var pAxis = new SDL.PenAxisEvent
                {
                    X = sdl_event.Button.X,
                    Y = sdl_event.Button.Y,
                    Value = 1.0f,
                    Axis = SDL.PenAxis.Pressure
                };
                this.pen.Up(renderer, canvas, pAxis);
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