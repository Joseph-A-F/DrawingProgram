using System.Drawing;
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
    // private RecycledList testCarousel;

    public UITest()
    {
    }


    public Element BuildUI()
    {
        // testCarousel = new RecycledList(context);
        // testCarousel.SetOrientation(UIOrientation.Vertical);
        // testCarousel.SetSpace(UISpace.Fit); // Fill available space
        // testCarousel.SetFitElementCount(10);
        // testCarousel.SetAlign(UIAlign.Center);
        // testCarousel.padding.SetSolid(true);


        // testCarousel.ItemCount = 50000;
        // testCarousel.ItemSize = 40f; 
        // testCarousel.OnCreateElement = (ctx) => new Label(ctx);
        // testCarousel.OnUpdateElement = (element, index) => 
        // {
        //     if (element is Label label)
        //     {
        //         label.SetText($"Carousel Item {index}");
        //     }
        // };


        // return new Element(context)
        //     .Child(new RecycledElement(context)
        //     .SetOnCreateElement((context) => new Label(context))
        //     .SetOnUpdateElement((element, index) => 
        //     {
        //         if (element is Label label)
        //         {
        //             label.SetText($"Recycled Element {index}");
        //         }
        //     }))
        // .SpawnBelow();

        return new Element(context)
            // .SetSpace(UISpace.Fill)
            .Child(new Element(context).SetOrientation(UIOrientation.Horizontal)
                    .Child(new Element(context).SetOrientation(UIOrientation.Vertical)
                        .Child(new Clock(context))
                        .Child(new FPSTicker(context))
                        .Child(new Label(context).SetText("Project Name"))
                        .SetSpace(UISpace.Fill)
                            .SetAlign(UIAlign.Left))
                    .Child(new Element(context).SetOrientation(UIOrientation.Vertical)
                        .Child(new Label(context).SetText("Brush").SetClickAction(() => { Console.WriteLine("Brush Clicked!"); }))
                        .Child(new Label(context).SetText("Eraser").SetClickAction(() => { Console.WriteLine("Eraser Clicked!"); }))
                        .Child(new Label(context).SetText("Fill").SetClickAction(() => { Console.WriteLine("Fill Clicked!"); }))
                        .Child(new Label(context).SetText("Fill").SetClickAction(() => { Console.WriteLine("Fill Clicked!"); }))
                        .Child(new Label(context).SetText("Fill").SetClickAction(() => { Console.WriteLine("Fill Clicked!"); }))
                        .SetSpace(UISpace.Fill)
                        .SetAlign(UIAlign.Right))
                    )
            .SetClickAction(() => { Console.WriteLine("Element Clicked!"); })
            .SetSpace(UISpace.Fill)
            .SpawnBelow();
        // return new Label(context).SetText("Test5")
        // .Child(new Label(context).SetText("jkfs"))
        // .Child(new Label(context).SetText("fdksfjksdjkf"))
        // .Child(new Label(context).SetText("fdjsfjdf"))
        // .SpawnBelow();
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
        return new Label(context).SetText("Test5").SetAlign(UIAlign.Center)
            .Child(new Label(context).SetText("jkfs"))
            .Child(new Label(context).SetText("fdksfjksdjkf"))
            .Child(new Label(context).SetText("fdjsfjdf"))
            .Child(new Element(context))
            .SetOrientation(UIOrientation.Horizontal)
        .SpawnBelow();
    }

    internal void Start()
    {
        SDLWindowConfigurationHelper.LoadWindowConfiguration(out nint window,
                                                             out nint renderer);
        this.window = window;
        this.renderer = renderer;
        this.context = new Context(
            window,
            renderer
        );
        this.start_tick = SDL.GetTicks();
        this.frame_count = 0;
        this.ui_tree = BuildUI(); // Rebuilding UI in loop to preview the layout in dotnet watch. 
        // this.ui_tree_2 = BuildUI2(); // Rebuilding UI in loop to preview the layout in dotnet watch. 
        while (running)
        {
            Loop(renderer);
        }
        SDLWindowConfigurationHelper.SaveWindowConfiguration(window);
    }

    private void Loop(nint renderer)
    {

        // this.ui_tree = BuildUI(); 
        
        while (SDL.PollEvent(out var sdl_event))
        {
            System.Console.WriteLine("fmsdfkds");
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
                    // ui_tree_2 = BuildUI2();
                }
            }
            ui_tree.HandleEvent(sdl_event);
        }
        ui_tree.Update();
        // ui_tree_2.Update();
        SDL.SetRenderDrawColor(renderer, 255 / 5, 255 / 5, 255 / 5, 255);
        SDL.RenderClear(renderer);
        // ui_tree.DebugPrintTree();
        Console.Clear();
        // ui_tree_2.DebugDraw();
        // ui_tree_2.DebugDraw();
        ui_tree.Measure();
        // ui_tree_2.Measure();
        SDL.GetWindowSize(window, out int w, out int h);
        ui_tree.Arrange(new RectangleF(0, 0, w, h));
        // ui_tree_2.Arrange(new RectangleF(0, 0, w, h));
        // ui_tree.DrawDebugDesireSize(renderer);
        foreach (var child in ui_tree)
        {
            child.DebugDraw();
            child.Draw();
        }
        // foreach (var child in ui_tree_2)
        // {
            // child.Draw();
            // child.DebugDraw();
        // }
        // var average_fps = frame_count / (uint)(SDL.GetTicks() - start_tick);
        // frame_count++;
        // System.Console.WriteLine(frame_count + " " + SDL.GetTicks());
        // SDL.SetWindowTitle(window, $"{average_fps}");
        SDL.RenderPresent(renderer);
    }
}
