namespace DrawingProgram.UI;

public class Context
{
    public nint window;
    public nint renderer;


    public Context(nint window, nint renderer)
    {
        this.window = window;
        this.renderer = renderer;
    }
}
