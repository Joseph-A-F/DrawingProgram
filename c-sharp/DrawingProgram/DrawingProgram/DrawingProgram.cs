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
Split each step into their own edits and commits

Step 0: 
Create steps for me to delete the obj and bin folders of the project from the github repository 

Step 1: 
Reimplement Helper Functions for Window saving and loading and make them use JSON 

Step 2: 
Setup for Canvas Saving pattern 

 - Project is a folder 
  - Each canvaslayer is it's own folder 
  - Each canvaslayer folder contains a json file with chunk data, and the chunk textures saved as png files 

Create an initial system for saving and loading canvases. the current DrawingProgram would just load a canvas defined in the code for the path. 
*/


class DrawingProgram
{
    private static bool running = true;
    private nint window;
    private nint renderer;

    private CanvasLayer canvas;
    private Pen pen;


    public void Start()
    {
        SDLWindowConfigurationHelper.LoadWindowConfiguration(out nint window, out nint renderer);

        this.window = window;
        this.renderer = renderer;

        // Try to load existing canvas, otherwise create new
        string projectFolder = "default_project";
        string layerName = "layer1";
        string layerPath = Path.Combine(projectFolder, layerName);

        if (Directory.Exists(layerPath) && File.Exists(Path.Combine(layerPath, "layer_meta.json")))
        {
            try
            {
                this.canvas = CanvasLayer.Load(renderer, projectFolder, layerName);
                System.Console.WriteLine("Loaded existing canvas.");
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Failed to load canvas: {ex.Message}. Creating new one.");
                this.canvas = new CanvasLayer(renderer, 1400);
            }
        }
        else
        {
            this.canvas = new CanvasLayer(renderer, 1400);
            this.canvas.ProjectFolder = projectFolder;
            this.canvas.LayerName = layerName;
            System.Console.WriteLine("Created new canvas.");
        }

        this.pen = new Pen();

        while (running)
        {
            Loop(renderer);
        }

        // Save on normal exit
        this.canvas.Save(renderer);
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
                this.canvas.Save(renderer);
                SDLWindowConfigurationHelper.SaveWindowConfiguration(window);
                running = false;
            }

            // Pen Pressure or Pen Down
            SDL.PenAxis axis = sdl_event.PAxis.Axis;
            
            bool pen_pressure = type == (uint)SDL.EventType.PenAxis
                && axis == SDL.PenAxis.Pressure
                && sdl_event.PAxis.Value > 0;
            
            bool pen_down = type == (uint)SDL.EventType.PenDown || type == (uint)SDL.EventType.MouseButtonDown;
            
            bool pen_up = type == (uint)SDL.EventType.PenUp || type == (uint)SDL.EventType.MouseButtonUp;

            bool pen_motion = type == (uint)SDL.EventType.PenMotion || type == (uint)SDL.EventType.MouseMotion;

            // Pen Up
            if (pen_up)
            {
                this.pen.Up(renderer, canvas, sdl_event.PAxis);
            }
            
            if (pen_pressure || pen_down)
            {
                this.pen.Down(canvas, sdl_event.PAxis);
            }

            if (pen_motion && pen.IsDown()){
                SDL.PenAxisEvent pAxis = new SDL.PenAxisEvent();
                
                pAxis.X = sdl_event.Motion.X;
                pAxis.Y = sdl_event.Motion.Y;
                
                this.pen.Down(canvas,pAxis);
            }

            if (type == (uint)SDL.EventType.KeyDown && sdl_event.Key.Key == SDL.Keycode.R)
            {
                this.canvas.Recenter();
                this.canvas.ResetZoom();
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

        Console.WriteLine("Pen is Down? " + pen.IsDown());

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