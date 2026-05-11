using System;
using System.Collections;
using System.Drawing;
using System.Formats.Tar;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using SDL3;

namespace DrawingProgram.UI;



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
        // for (int i = 0; i < circle_corner_points.Count; i++)
        // {
        //     var point = new Vector2(
        //         -circle_corner_points[i].X + 10 + X,
        //         circle_corner_points[i].Y + 10 + Y);
        //     points.Add(point);
        // }
        // for (int i = 0; i < circle_corner_points.Count; i++)
        // {
        //     var point = new Vector2(
        //         circle_corner_points[i].X + 10 + X + Width,
        //         circle_corner_points[i].Y + 10 + Y);
        //     points.Add(point);
        // }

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

public class Element : IEnumerable<Element>
{
    private nint texture_ptr;

    public Element()
    {

    }

    public List<Element> Children { get; set; } = new List<Element>();

    public virtual void Draw(nint renderer) { }

    public IEnumerator<Element> GetEnumerator()
    {
        return Children.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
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

    private SDL.FRect background_rect { get; set; } = new SDL.FRect();


    public Label()
    {

    }

    public override void Draw(nint renderer)
    {
        // var squircle = new RoundedRectangle(500, 500, 200, 100, 10);

        SDL.SetRenderDrawColor(renderer, 255, 255, 255, 255);

        var font = TTF.OpenFont("assets/fonts/DepartureMono-Regular.otf", 50);
        var text_surface = TTF.RenderTextSolid(font, Text, (nuint)Text.Length, color);
        var text_texture = SDL.CreateTextureFromSurface(renderer, text_surface);
        SDL.RenderTexture(renderer, text_texture, nint.Zero, new SDL.FRect
        {
            X = 100,
            Y = 100,
            W = 500,
            H = 500
        });

        // SDL.DestroyTexture(text_texture);
        // SDL.DestroySurface(text_surface);



        TTF.CloseFont(font);
    }
}
