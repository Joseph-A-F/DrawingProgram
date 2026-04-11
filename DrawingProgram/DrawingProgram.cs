using System.Runtime.InteropServices;
using System.Numerics;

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

Never use cli commands by yourself 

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
            if (type == (uint)SDL.EventType.PenUp || type == (uint)SDL.EventType.MouseButtonUp)
            {
                this.pen.Up(renderer, canvas, sdl_event.PAxis);
            }
            // Pen Pressure or Pen Down
            SDL.PenAxis axis = sdl_event.PAxis.Axis;
            if (type == (uint)SDL.EventType.PenAxis
                && axis == SDL.PenAxis.Pressure
                || type == (uint)SDL.EventType.PenDown)
            {
                this.pen.Down(canvas, sdl_event.PAxis);
            }

            // Mouse Wheel Zoom
            if (type == (uint)SDL.EventType.MouseWheel)
            {
                SDL.GetMouseState(out float mouse_x, out float mouse_y);
                this.canvas.FrameZoom(sdl_event.Wheel.IntegerY, new Vector2(mouse_x, mouse_y));
            }

            // Middle mouse hold to drag           
            if (type == (uint)SDL.EventType.MouseMotion && (SDL.GetMouseState(out _, out _) & SDL.MouseButtonFlags.Middle) != 0)
            {
                System.Console.WriteLine("Drag");
                this.canvas.FrameMove(sdl_event.Motion.XRel, sdl_event.Motion.YRel);
            }

            if (type == (uint)SDL.EventType.KeyDown && sdl_event.Key.Key == SDL.Keycode.Left)
            {
                canvas.FrameMove(100, 0);
            }
            if (type == (uint)SDL.EventType.KeyDown && sdl_event.Key.Key == SDL.Keycode.Right)
            {
                canvas.FrameMove(-100, 0);
            }
            if (type == (uint)SDL.EventType.KeyDown && sdl_event.Key.Key == SDL.Keycode.Down)
            {
                canvas.FrameMove(0, -100);
            }

            if (type == (uint)SDL.EventType.KeyDown && sdl_event.Key.Key == SDL.Keycode.Up)
            {
                canvas.FrameMove(0, 100);
            }


        }

        SDL.SetRenderDrawColor(renderer, 255 / 2, 255 / 2, 255 / 2, 255);
        SDL.RenderClear(renderer);
        {
            canvas.Render(renderer);
            if (pen.IsDown())
            {
                canvas.RenderChunkGrid(renderer);
            }
            pen.Render(renderer);
        }
        SDL.RenderPresent(renderer);
    }
}