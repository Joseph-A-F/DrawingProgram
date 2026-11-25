using System.Drawing;
using System.Runtime.InteropServices;
using SDL3;
using static SDL3.SDL;

namespace DrawingProgram.UI;

public class Label : Element
{
    public string Text { get; set; } = "";
    private nint text_texture_ptr = nint.Zero;
    private nint text_surface_ptr = nint.Zero;
    private SDL.Surface text_surface;
    private int fontsize = 20;
    private SDL.Color color = new SDL.Color
    {
        R = 255,
        G = 255,
        B = 255,
        A = 255
    };
    private string text;

    private SDL.FRect background_rect { get; set; } = new SDL.FRect();


    public Label(Context context) : base(context)
    {
        margin.SetShape(100, 100);
        padding.Fit();
        padding.SetSolid(true);
    }


    public override void Draw()
    {
        base.Draw();
        SDL.RenderTexture(context.renderer, text_texture_ptr, nint.Zero, new SDL.FRect
        {
            X = margin.actual_rect.X,
            Y = margin.actual_rect.Y,
            W = margin.actual_rect.Width,
            H = margin.actual_rect.Height
        });

    }

    public Label SetText(string text)
    {
        SDL.SetRenderDrawColor(context.renderer, 255, 255, 255, 255);
        if (this.text_texture_ptr != nint.Zero) SDL.DestroyTexture(this.text_texture_ptr);
        if (this.text_surface_ptr != nint.Zero) SDL.DestroySurface(this.text_surface_ptr);
        // this.text_surface_ptr = nint.Zero;
        // this.text_surface_ptr = nint.Zero;

        this.text = text;
        var font = TTF.OpenFont(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "fonts", "DepartureMono-Regular.otf"), fontsize);
        this.text_surface_ptr = TTF.RenderTextSolid(font, text, (nuint)text.Length, color);
        if (text_surface_ptr == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to render text: {SDL.GetError()}");
        }
        this.text_surface = Marshal.PtrToStructure<SDL.Surface>(text_surface_ptr);
        this.text_texture_ptr = SDL.CreateTextureFromSurface(context.renderer, text_surface_ptr);
        margin.shape_rect = new Rectangle(0, 0, text_surface.Width, text_surface.Height);
        TTF.CloseFont(font);
        return this;
    }
    public Element SetFontSize(int size)
    {
        this.fontsize = size;
        return SetText(text);
    }

    ~Label()
    {
        SDL.DestroySurface(text_surface_ptr);
        SDL.DestroyTexture(text_texture_ptr);
    }

}
