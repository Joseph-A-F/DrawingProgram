using System.ComponentModel;
using System.Drawing;
using System.Numerics;
using SDL3;

namespace DrawingProgram.UI;

public class Margin
{
    public RectangleF actual_rect = new RectangleF(0, 0, 0, 0);
    public RectangleF shape_rect = new RectangleF(0, 0, 0, 0);
    private Vector2 velocity;

    private float repulse_factor = 0.0f;

    public void DebugDraw(Element element)
    {
        SDL.SetRenderDrawColor(element.context.renderer, 0, 0, 255, 255 / 4);

        // //Rect
        SDL.RenderLine(element.context.renderer, actual_rect.Left, actual_rect.Top, actual_rect.Right, actual_rect.Top);
        SDL.RenderLine(element.context.renderer, actual_rect.Right, actual_rect.Top, actual_rect.Right, actual_rect.Bottom);
        SDL.RenderLine(element.context.renderer, actual_rect.Left, actual_rect.Bottom, actual_rect.Right, actual_rect.Bottom);
        SDL.RenderLine(element.context.renderer, actual_rect.Left, actual_rect.Top, actual_rect.Left, actual_rect.Bottom);
        SDL.RenderLine(element.context.renderer, actual_rect.Left, actual_rect.Top, actual_rect.Right, actual_rect.Bottom);
        SDL.RenderLine(element.context.renderer, actual_rect.Right, actual_rect.Top, actual_rect.Left, actual_rect.Bottom);
        // //Axis
        SDL.SetRenderDrawColor(element.context.renderer, 0, 255 / 2, 0, 255 / 4);

        SDL.RenderLine(element.context.renderer, shape_rect.Left, shape_rect.Top, shape_rect.Right, shape_rect.Top);
        SDL.RenderLine(element.context.renderer, shape_rect.Right, shape_rect.Top, shape_rect.Right, shape_rect.Bottom);
        SDL.RenderLine(element.context.renderer, shape_rect.Left, shape_rect.Bottom, shape_rect.Right, shape_rect.Bottom);
        SDL.RenderLine(element.context.renderer, shape_rect.Left, shape_rect.Top, shape_rect.Left, shape_rect.Bottom);
        SDL.RenderLine(element.context.renderer, shape_rect.Left, shape_rect.Top, shape_rect.Right, shape_rect.Bottom);
        SDL.RenderLine(element.context.renderer, shape_rect.Right, shape_rect.Top, shape_rect.Left, shape_rect.Bottom);
        // //Axis
        SDL.SetRenderDrawColor(element.context.renderer, 255 / 2, 0, 0, 255 / 4);

        // SDL.RenderLine(element.context.renderer, center.X - 10000, center.Y, center.X + 10000, center.Y);
        // SDL.RenderLine(element.context.renderer, center.X, center.Y - 10000, center.X, center.Y + 10000);
    }

    public void SetShape(int v1, int v2)
    {
        shape_rect.Width = v1;
        shape_rect.Height = v2;
    }

    public void Update(Element element, Margin[] margins)
    {
        // Update shape rect position to center in padding 
        shape_rect.X = element.padding.center.X - (shape_rect.Width / 2);
        shape_rect.Y = element.padding.center.Y - (shape_rect.Height / 2);


        // if (this.isEmpty()) return;
        // System.Console.WriteLine($"updating with {margins.Count()} influences");
        RectangleF diff = new RectangleF();
        diff.X = (shape_rect.X - actual_rect.X) / 100;
        diff.Y = (shape_rect.Y - actual_rect.Y) / 100;

        diff.Width = (shape_rect.Width - actual_rect.Width) / 60;
        diff.Height = (shape_rect.Height - actual_rect.Height) / 60;
        // System.Console.WriteLine(diff);
        // if (diff.X > 0) velocity.X += 2;
        // if (diff.X < 0) velocity.X += -2;
        // if (diff.Y > 0) velocity.Y += 2;
        // if (diff.Y < 0) velocity.Y += -2;
        // if (Math.Abs(diff.Y) > 0) velocity.Y += 1;
        velocity.X += diff.X;
        velocity.Y += diff.Y;

        foreach (var margin in margins)
        {
            var repulsion = CalculateRepulsion(margin);
            velocity += repulsion;
            // actual_rect.Width -= repulsion.Y / 6;
            // actual_rect.Height -= repulsion.X / 6;
        }

        // velocity.X += acceleration.X;
        // velocity.Y += acceleration.Y;

        actual_rect.X += velocity.X;
        actual_rect.Y += velocity.Y;
        actual_rect.Width += diff.Width;
        actual_rect.Height += diff.Height;


        if (actual_rect.X < 0)
        {
            velocity.X = -4;
            actual_rect.X = 0;
            velocity.X = 0;
        }
        if (actual_rect.Y < 0)
        {
            velocity.Y *= -1;
            actual_rect.Y = 0;
            velocity.Y = 0;
        }
        velocity *= 0.001f;
        // acceleration *= 0.001f;
        // actual_rect.Width -= velocity.X / 2;
        // actual_rect.Height -= velocity.Y / 2;

    }

    public void AddVelocity(float v1, float v2)
    {
        velocity.X += v1;
        velocity.Y += v2;
    }

    private Vector2 CalculateRepulsion(Margin margin)
    {
        float dx = (margin.actual_rect.X - actual_rect.X);
        float dy = (margin.actual_rect.Y - actual_rect.Y);
        double distance_squared = (dx * dx) + (dy * dy);
        if (distance_squared < 1.0) return new Vector2(0, .01f);
        float strength = -100.0f;
        float force = (float)(strength / distance_squared);

        float distance = (float)Math.Sqrt(distance_squared);
        return new Vector2(
            (float)((dx / (distance)) * force * Math.Pow(2, margin.repulse_factor)),
            (float)((dy / (distance)) * force * Math.Pow(2, margin.repulse_factor))
        );
    }

    private bool isEmpty()
    {
        return shape_rect.X * shape_rect.Y == 0;
    }

    internal void SetRepulse(double v)
    {
        repulse_factor = (float)v;
    }
}



/**
Things to do:

TODO Two rects content and margins 
TODO Physics parameters 

TODO Rebuilding Tree Signal 

*/


/**
Rethinking UI Structure:

Element 


    Margin either Fit or Fill
    Padding percentage compared to content = 1.5 

    anchor - center position of element and it's children 
    position - center position of element itself 
    content_rect - content
    Padding - can squish 
    margin_rect - margin  

    Structure:
    Element {
        Margin{
            Padding{
                Content 
            }
            Children Elements{
            }
        }
    }
    
    initialized with position = anchor





*/