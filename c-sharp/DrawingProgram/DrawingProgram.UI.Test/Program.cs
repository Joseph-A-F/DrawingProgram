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

        new UITest().Start();
    }
}


public class UITest
{
    private bool running = true;
    private nint window;
    private nint renderer;
    private Context context;
    private Element ui_tree;

    public UITest()
    {
    }

    public Element BuildUI()
    {
        return new Element(context)
        .SetAlign(UIAlign.Center)
        .Child(new Clock(context))
        .Child(new Label(context).SetText("Fuck"))
        .Child(new Label(context).SetText("Fuck4")
                        .Child(new Label(context).SetText("Fuck5"))
                        .Child(new Label(context).SetText("Fuck6"))
                        .Child(new Label(context).SetText("Fuck6-1"))
                        .Child(new Label(context).SetText("Fuck6-2"))
                        .SetOrientation(UIOrientation.Horizontal)
                        )
        .Child(new Label(context).SetText("Fuck2"))
        .Child(new Label(context).SetText("Fuck3"))
        .Child(new Label(context).SetText("Fuck7"))
        .Child(new Label(context).SetText("Fuck8"));
    }

    internal void Start()
    {
        SDLWindowConfigurationHelper.LoadWindowConfiguration(out nint window, out nint renderer);
        this.window = window;
        this.renderer = renderer;
        this.context = new Context(
            window,
            renderer
        );

        this.ui_tree = BuildUI(); // Rebuilding UI in loop to preview the layout in dotnet watch. 
        while (running)
        {
            Loop(renderer);
        }
        SDLWindowConfigurationHelper.SaveWindowConfiguration(window);
    }

    private void Loop(nint renderer)
    {

        // this.ui_tree = BuildUI(); // Rebuilding UI in loop to preview the layout in dotnet watch. 
        while (SDL.PollEvent(out var sdl_event))
        {

            uint type = sdl_event.Type;
            if (type == (uint)SDL.EventType.Quit)
            {
                running = false;
            }
            if (type == (uint)SDL.EventType.User)
            {
                if (sdl_event.User.Code == 444)
                {
                    ui_tree = BuildUI();
                }
            }
        }
        // ui_tree.Update();
        SDL.SetRenderDrawColor(renderer, 255 / 5, 255 / 5, 255 / 5, 255);
        SDL.RenderClear(renderer);
        ui_tree.DebugPrintTree();
        foreach (var element in ui_tree)
        {

            element.DebugDraw();
            element.Draw();
        }
        SDL.RenderPresent(renderer);
    }
}
