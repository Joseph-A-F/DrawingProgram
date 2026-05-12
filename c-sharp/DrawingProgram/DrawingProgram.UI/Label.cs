using System.Drawing;
using System.Runtime.InteropServices;
using SDL3;

namespace DrawingProgram.UI;

public class Label : Element
{

    public string Text { get; set; } = "";


    public SDL.Color background_color = new SDL.Color()
    {
        R = (byte)255,
        G = (byte)255,
        B = (byte)255,
        A = (byte)255
    };

    public SDL.Color color = new SDL.Color()
    {
        R = (byte)255,
        G = (byte)255,
        B = (byte)255,
        A = (byte)255
    };
    private nint text_texture_ptr;
    private nint text_surface_ptr;
    private SDL.Surface text_surface;
    private int fontsize = 40;

    private SDL.FRect background_rect { get; set; } = new SDL.FRect();


    public Label(Context context) : base(context)
    {
        Solid = true;
        UpdateArrangement();

    }


    public override void Draw()
    {
        base.Draw();
        SDL.RenderTexture(context.renderer, text_texture_ptr, nint.Zero, new SDL.FRect
        {
            X = margin.X,
            Y = margin.Y,
            W = margin.Width,
            H = margin.Height
        });

    }

    public Element SetText(string text)
    {
        SDL.SetRenderDrawColor(context.renderer, 255, 255, 255, 255);

        var font = TTF.OpenFont(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "fonts", "DepartureMono-Regular.otf"), fontsize);
        this.text_surface_ptr = TTF.RenderTextSolid(font, text, (nuint)text.Length, color);
        if (text_surface_ptr == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to render text: {SDL.GetError()}");
        }
        this.text_surface = Marshal.PtrToStructure<SDL.Surface>(text_surface_ptr);
        this.text_texture_ptr = SDL.CreateTextureFromSurface(context.renderer, text_surface_ptr);
        margin = new Rectangle((int)(center.X - text_surface.Width / 2), (int)(center.Y - text_surface.Height / 2), text_surface.Width, text_surface.Height);
        TTF.CloseFont(font);
        return this;
    }
    public Element SetFontSize(int size)
    {
        this.fontsize = size;
        return this;
    }

    ~Label()
    {
        SDL.DestroySurface(text_surface_ptr);
        SDL.DestroyTexture(text_texture_ptr);
    }

}
