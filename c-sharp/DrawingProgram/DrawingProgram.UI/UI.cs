using System;
using System.Collections;
using System.Drawing;
using System.Formats.Tar;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
using SDL3;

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

public class RoundedRectangle : IEnumerable<Vector2>
{

    public float X { get; set; } = 10;
    public float Y { get; set; } = 10;
    public float Width { get; set; } = 10;
    public float Height { get; set; } = 10;
    public float Radius { get; set; } = 10;

    private List<Vector2> points;

    public RoundedRectangle(float x, float y, float width, float height, float radius)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
        Radius = radius;
        Calculate(10);
    }

    public List<Vector2> Calculate(int resolution)
    {
        List<Vector2> points = new List<Vector2>();
        List<Vector2> circle_corner_points = new List<Vector2>();
        var max_radius = 0;
        if (Width < Height)
        {
            max_radius = (int)(Width / 2);
        }
        else
        {
            max_radius = (int)(Height / 2);
        }
        for (int x_point = 0; x_point < max_radius; x_point += 10)
        {
            var y_point = Math.Sqrt(Math.Pow(max_radius, 2) - Math.Pow(x_point, 2));
            circle_corner_points.Add(new Vector2(x_point, (float)y_point));
        }
        // 1. TOP-RIGHT
        for (int i = 0; i < circle_corner_points.Count; i++)
        {
            points.Add(new Vector2(
                circle_corner_points[i].X + X + Width,
                -circle_corner_points[i].Y + Y));
        }

        // 2. BOTTOM-RIGHT
        for (int i = 0; i < circle_corner_points.Count; i++)
        {
            points.Add(new Vector2(
                circle_corner_points[i].X + X + Width,
                circle_corner_points[i].Y + Y + Height));
        }

        // 3. BOTTOM-LEFT
        for (int i = 0; i < circle_corner_points.Count; i++)
        {
            points.Add(new Vector2(
                -circle_corner_points[i].X + X,
                circle_corner_points[i].Y + Y + Height));
        }

        // 4. TOP-LEFT
        for (int i = 0; i < circle_corner_points.Count; i++)
        {
            points.Add(new Vector2(
                -circle_corner_points[i].X + X,
                -circle_corner_points[i].Y + Y));
        }
        this.points = points;
        return points;
    }

    public IEnumerator GetEnumerator()
    {
        return points.GetEnumerator();
    }

    IEnumerator<Vector2> IEnumerable<Vector2>.GetEnumerator()
    {
        return (IEnumerator<Vector2>)GetEnumerator();
    }
}

public enum UIAlign
{
    Left,
    Center,
    Right
}
public enum UIMargin
{
    FitToScreen,
    FitToContent
}

public class Element : IEnumerable<Element>
{
    public UIAlign Align { get; set; } = UIAlign.Center;
    public UIMargin Margin { get; set; } = UIMargin.FitToScreen;

    private nint texture_ptr;

    protected Vector2 center_position = new Vector2();
    protected Context context;
    protected Rectangle rect;

    public Element(Context context)
    {
        this.context = context;
        rect = new Rectangle(0, 0, 0, 0);
        if (Align == UIAlign.Center)
        {
            var window_size_check = SDL.GetWindowSize(context.window, out int width, out int height);
            // System.Console.WriteLine("Window size check: " + window_size_check);
            center_position = new Vector2(width / 2, height / 2);
        }
    }

    public List<Element> Children { get; set; } = new List<Element>();

    public virtual void Update()
    {
        foreach (var child in Children)
        {
            child.Update();
        }
    }
    public virtual void Draw() { }

    public IEnumerator<Element> GetEnumerator()
    {
        return Children.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public virtual void DebugDraw()
    {
        SDL.SetRenderDrawColor(context.renderer, 255 / 2, 255, 255, 255 / 4);
        //Rect
        SDL.RenderLine(context.renderer, rect.Left, rect.Top, rect.Right, rect.Top);
        SDL.RenderLine(context.renderer, rect.Right, rect.Top, rect.Right, rect.Bottom);
        SDL.RenderLine(context.renderer, rect.Left, rect.Bottom, rect.Right, rect.Bottom);
        SDL.RenderLine(context.renderer, rect.Left, rect.Top, rect.Left, rect.Bottom);
        SDL.RenderLine(context.renderer, rect.Left, rect.Top, rect.Right, rect.Bottom);
        SDL.RenderLine(context.renderer, rect.Right, rect.Top, rect.Left, rect.Bottom);
        //Axis
        SDL.RenderLine(context.renderer, center_position.X - 10000, center_position.Y, center_position.X + 10000, center_position.Y);
        SDL.RenderLine(context.renderer, center_position.X, center_position.Y - 10000, center_position.X, center_position.Y + 10000);
    }
}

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

    private SDL.FRect background_rect { get; set; } = new SDL.FRect();


    public Label(Context context) : base(context)
    {

        SDL.SetRenderDrawColor(context.renderer, 255, 255, 255, 255);



    }

    public override void Update()
    {
        base.Update();
        var font = TTF.OpenFont(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "fonts", "DepartureMono-Regular.otf"), 50);
        this.text_surface_ptr = TTF.RenderTextSolid(font, Text, (nuint)Text.Length, color);
        if (text_surface_ptr == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to render text: {SDL.GetError()}");
        }
        this.text_surface = Marshal.PtrToStructure<SDL.Surface>(text_surface_ptr);
        this.text_texture_ptr = SDL.CreateTextureFromSurface(context.renderer, text_surface_ptr);
        rect = new Rectangle((int)(center_position.X - text_surface.Width / 2), (int)(center_position.Y - text_surface.Height / 2), text_surface.Width, text_surface.Height);
        TTF.CloseFont(font);
    }

    public override void Draw()
    {
        // var squircle = new RoundedRectangle(500, 500, 200, 100, 10);


        SDL.RenderTexture(context.renderer, text_texture_ptr, nint.Zero, new SDL.FRect
        {
            X = rect.X,
            Y = rect.Y,
            W = rect.Width,
            H = rect.Height
        });



    }

    ~Label()
    {
        SDL.DestroySurface(text_surface_ptr);
        SDL.DestroyTexture(text_texture_ptr);
    }

}
