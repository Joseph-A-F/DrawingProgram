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
    private ulong start_tick;
    private int frame_count;
    private Element ui_tree;
    private Element ui_tree_2;

    public UITest()
    {
    }

    public Element BuildUI()
    {
        return new Element(context)
        .SetAlign(UIAlign.Center)
        .Child(new Label(context).SetText("Test5")
            .Child(new Label(context).SetText("Subchild"))
            .Child(new Label(context).SetText("Subchild1"))
            .Child(new Label(context).SetText("Subchild2"))
            .Child(new Label(context).SetText("Subchild3"))
            .Child(new Label(context).SetText("Subchild4"))
        ).SpawnBelow();
        return new Element(context)
        .SetAlign(UIAlign.Center)
        .Child(new Clock(context))
        .Child(new Label(context).SetText("Test").SetFontSize(40))
        .Child(new Label(context).SetText("Test1"))
        .Child(new Label(context).SetText("Test2"))
        .Child(new Label(context).SetText("Test3"))
        .Child(new Label(context).SetText("Test4"))
        .Child(new Label(context).SetText("Test5")
            .Child(new Label(context).SetText("Subchild"))
            .Child(new Label(context).SetText("Subchild1"))
            .Child(new Label(context).SetText("Subchild2"))
            .Child(new Label(context).SetText("Subchild3"))
            .Child(new Label(context).SetText("Subchild4"))
        .Child(new Label(context).SetText("Subchild5"))
        )
        .Child(new Label(context).SetText("Test6"))
        .Child(new Label(context).SetText("Test7"))
        .Child(new Label(context).SetText("Test8"))
        .Child(new Label(context).SetText("Test9"))
        .SpawnBelow();
        return new Label(context).SetText("Test5")
            .Child(new Label(context).SetText("jkfs"))
            .Child(new Label(context).SetText("fdksfjksdjkf"))
            .Child(new Label(context).SetText("fdjsfjdf"))
        .SpawnBelow();
    }

    public Element BuildUI2()
    {
        // return new Element(context)
        // .SetAlign(UIAlign.Center)
        // .Child(new Clock(context))
        // .Child(new Label(context).SetText("Test").SetFontSize(40))
        // .Child(new Label(context).SetText("Test1"))
        // .Child(new Label(context).SetText("Test2"))
        // .Child(new Label(context).SetText("Test3"))
        // .Child(new Label(context).SetText("Test4"))
        // .Child(new Label(context).SetText("Test5")
        //     .Child(new Label(context).SetText("Subchild"))
        //     .Child(new Label(context).SetText("Subchild1"))
        //     .Child(new Label(context).SetText("Subchild2"))
        // )
        // .Child(new Label(context).SetText("Test6"))
        // .Child(new Label(context).SetText("Test7"))
        // .Child(new Label(context).SetText("Test8"))
        // .Child(new Label(context).SetText("Test9"))
        // .SpawnBelow();
        return new Label(context).SetText("Test5")
            .Child(new Label(context).SetText("jkfs"))
            .Child(new Label(context).SetText("fdksfjksdjkf"))
            .Child(new Label(context).SetText("fdjsfjdf"))
            .Child(new Element(context))
            .SetOrientation(UIOrientation.Horizontal)
        .SpawnBelow();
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
        this.start_tick = SDL.GetTicks();
        this.frame_count = 0;
        this.ui_tree = BuildUI(); // Rebuilding UI in loop to preview the layout in dotnet watch. 
        this.ui_tree_2 = BuildUI2(); // Rebuilding UI in loop to preview the layout in dotnet watch. 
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
                    ui_tree_2 = BuildUI2();
                }
            }
        }
        ui_tree.Update();
        ui_tree_2.Update();
        SDL.SetRenderDrawColor(renderer, 255 / 5, 255 / 5, 255 / 5, 255);
        SDL.RenderClear(renderer);
        // ui_tree.DebugPrintTree();
        Console.Clear();
        ui_tree.DebugDraw();
        // ui_tree_2.DebugDraw();
        foreach (var element in ui_tree)
        {
            element.DebugDraw();
            element.Draw();
        }

        foreach (var element in ui_tree_2)
        {
            // element.DebugDraw();
            // element.Draw();
        }

        // var average_fps = frame_count / (uint)(SDL.GetTicks() - start_tick);
        // frame_count++;
        // System.Console.WriteLine(frame_count + " " + SDL.GetTicks());
        // SDL.SetWindowTitle(window, $"{average_fps}");
        SDL.RenderPresent(renderer);
    }
}
