using System.Reflection.Emit;
using DrawingProgram;
using DrawingProgram.UI;
using SDL3;

namespace DrawingProgram.UI.Test;

class Program
{
    private static bool running = true;

    public static void Main(string[] args)
    {
        SDL3.TTF.Init();
        new UITest().Start();
    }
}


public class UITest
{
    private bool running = true;

    public UITest()
    {
    }

    public static Element BuildUI()
    {
        return new Element
        {
            Children =
            {
                new Label
                {
                    Text = "Hello World",
                },
            },
        };
    }

    internal void Start()
    {
        SDLWindowConfigurationHelper.LoadWindowConfiguration(out nint window, out nint renderer);
        while (running)
        {
            Loop(renderer);
        }
        SDLWindowConfigurationHelper.SaveWindowConfiguration(window);
    }

    private void Loop(nint renderer)
    {
        var ui_tree = BuildUI(); // Rebuilding UI in loop to preview the layout in dotnet watch. 

        while (SDL.PollEvent(out var sdl_event))
        {

            uint type = sdl_event.Type;
            if (type == (uint)SDL.EventType.Quit)
            {
                running = false;
            }
        }

        SDL.SetRenderDrawColor(renderer, 255 / 5, 255 / 5, 255 / 5, 255);
        SDL.RenderClear(renderer);
        foreach (var element in ui_tree)
        {
            element.Draw(renderer);
        }
        SDL.RenderPresent(renderer);
    }
}