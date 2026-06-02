using System.Drawing;
using System.Globalization;
using System.Numerics;
using SDL3;

namespace DrawingProgram.UI;

public class Layout
{
    public RectangleF rect;
    public RectangleF parent_padding_rect;

    public UISpace space = UISpace.Fill;

    public UIAlign alignment = UIAlign.Center;

    public UIOrientation orientation = UIOrientation.Vertical;

    public Vector2 center;
    public bool solid = false;

    public void Update(Element element)
    {

    }

    private void MoveChildren(Vector2 parent_position, List<Element> children)
    {
        foreach (var child in children)
        {
            child.padding.SetPosition(parent_position);
            MoveChildren(parent_position, child.Children);
        }
    }

    public void SetPosition(Vector2 new_position)
    {
        // System.Console.WriteLine($"new positon: {new_position}");
        rect.X += new_position.X;
        rect.Y += new_position.Y;
        center += new_position;
    }

    private void FitToRect(RectangleF rect)
    {
        this.rect = rect;
        center = new Vector2(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
    }

    public void DebugDraw(Element element)
    {
        SDL.SetRenderDrawColor(element.context.renderer, 255, 0, 0, 255 / 4);

        // //Rect
        SDL.RenderLine(element.context.renderer, rect.Left, rect.Top, rect.Right, rect.Top);
        SDL.RenderLine(element.context.renderer, rect.Right, rect.Top, rect.Right, rect.Bottom);
        SDL.RenderLine(element.context.renderer, rect.Left, rect.Bottom, rect.Right, rect.Bottom);
        SDL.RenderLine(element.context.renderer, rect.Left, rect.Top, rect.Left, rect.Bottom);
        SDL.RenderLine(element.context.renderer, rect.Left, rect.Top, rect.Right, rect.Bottom);
        SDL.RenderLine(element.context.renderer, rect.Right, rect.Top, rect.Left, rect.Bottom);
        // //Axis
        SDL.SetRenderDrawColor(element.context.renderer, 255 / 2, 0, 0, 255 / 4);

        SDL.RenderLine(element.context.renderer, center.X - 10000, center.Y, center.X + 10000, center.Y);
        SDL.RenderLine(element.context.renderer, center.X, center.Y - 10000, center.X, center.Y + 10000);
    }

    public override string ToString()
    {
        return center.ToString() + rect.ToString();
    }

    public void Fit()
    {
        this.space = UISpace.Fit;
    }

    public void Fill()
    {
        this.space = UISpace.Fill;
    }

    public void SetOrientation(UIOrientation horizontal)
    {
        this.orientation = horizontal;

    }

    public void SetSpace(UISpace space)
    {
        this.space = space;
    }

    public void SetSolid(bool v)
    {
        solid = v;
    }

    public void SetAlign(UIAlign center)
    {
        this.alignment = center;
    }
}
