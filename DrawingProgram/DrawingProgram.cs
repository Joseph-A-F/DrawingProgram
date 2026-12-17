using System.Runtime.InteropServices;
using System.Numerics;

using SDL3;

namespace DrawingProgram;

/*
Potential name ideas?: 

- LighthouseDraw
- LightDraw
- LightPen
- GelPen

*/

class DrawingProgram
{

    private static bool running = true;
    private nint window;
    private nint renderer;

    private CanvasLayer canvas;
    private Pen pen;

    public DrawingProgram()
    {
        /** TODO: program arguments
        
        loading user config 
        
        loading cache 

        loading files here 

        */

    }

    public void Start()
    {
        SDLWindowConfigurationHelper.LoadWindowConfiguration(out nint window, out nint renderer);
        this.window = window;
        this.renderer = renderer;

        // Try to load existing canvas, otherwise create new
        string projectFolder = "default_project";
        string layerName = "layer1";
        string layerPath = Path.Combine(projectFolder, layerName);

        SDL.SetRenderDrawColor(renderer, 255 / 2, 255 / 2, 255 / 2, 255);
        SDL.RenderClear(renderer);


        if (Directory.Exists(layerPath) && File.Exists(Path.Combine(layerPath, "layer_meta.json")))
        {
            try
            {
                this.canvas = CanvasLayer.Load(renderer, projectFolder, layerName);
                Console.WriteLine("Loaded existing canvas.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load canvas: {ex.Message}. Creating new one.");
                this.canvas = new CanvasLayer(renderer, 1400);
            }
        }
        else
        {
            this.canvas = new CanvasLayer(renderer, 1400)
            {
                ProjectFolder = projectFolder,
                LayerName = layerName
            };
            Console.WriteLine("Created new canvas.");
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
            var mod_state = SDL.GetModState();
            System.Console.WriteLine(mod_state);
            var mod_pressed = mod_state.HasFlag(SDL.Keymod.LGUI) || mod_state.HasFlag(SDL.Keymod.LCtrl);

            // Pen and Mouse drawing logic
            if (type == (uint)SDL.EventType.PenAxis)
            {
                this.pen.Down(sdl_event.PAxis);
            }
            if (type == (uint)SDL.EventType.PenMotion)
            {
                this.pen.Down(sdl_event.PMotion);
            }
            if (type == (uint)SDL.EventType.PenDown)
            {
                // System.Console.WriteLine("Pen Down");
                this.pen.Down(sdl_event.PAxis);
            }
            if (type == (uint)SDL.EventType.PenUp)
            {
                this.pen.Up(renderer, this.canvas, sdl_event.PAxis);
            }
            if (type == (uint)SDL.EventType.MouseMotion && pen.IsDown())
            {
                this.pen.Down(sdl_event.Motion);
            }
            if (type == (uint)SDL.EventType.KeyDown && sdl_event.Key.Key == SDL.Keycode.B)
            {
                this.pen.IsEraser = !this.pen.IsEraser;
            }
            if (type == (uint)SDL.EventType.KeyDown && sdl_event.Key.Key == SDL.Keycode.LeftBracket)
            {
                System.Console.WriteLine("Decreasing Thickness...");
                this.pen.ThicknessMove(-5);
            }
            if (type == (uint)SDL.EventType.KeyDown && mod_pressed && sdl_event.Key.Key == SDL.Keycode.Z)
            {
                System.Console.WriteLine("Undoing...");
                this.canvas.Undo(renderer);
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
            if (type == (uint)SDL.EventType.KeyDown && sdl_event.Key.Key == SDL.Keycode.RightBracket)
            {
                System.Console.WriteLine("Increasing Thickness...");
                pen.ThicknessMove(5);
            }

            if (type == (uint)SDL.EventType.KeyDown && sdl_event.Key.Key == SDL.Keycode.S && mod_pressed)
            {
                canvas.Save(renderer);
            }

        }

        // Console.WriteLine("Pen is Down? " + pen.IsDown());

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
