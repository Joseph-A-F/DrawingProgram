
using PenTest;
using SDL3;

namespace DrawingProgram;

class DrawingProgram
{
    private static bool running = true;

    private nint window;
    private nint renderer;


    public void Run()
    {
        SDLWindowConfigurationHelper.LoadWindowConfiguration(out nint window, out nint renderer);

        this.window = window;
        this.renderer = renderer;

        while (running)
        {
            Loop(renderer);
        }
        SDLWindowConfigurationHelper.SaveWindowConfiguration(window);
    }

    private static void Loop(nint renderer)
    {
        while (SDL.PollEvent(out var sdl_event))
        {
            if (sdl_event.Type == (uint)SDL.EventType.Quit)
            {
                running = false;
            }
        }

        SDL.SetRenderDrawColor(renderer, 255 / 2, 255 / 2, 255 / 2, 255);
        SDL.RenderClear(renderer);

        SDL.RenderPresent(renderer);
    }
}