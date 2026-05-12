using System.Collections;
using System.Drawing;
using System.Numerics;
using SDL3;

namespace DrawingProgram.UI;

public class Element : IEnumerable<Element>
{
    public UIAlign Align { get; set; } = UIAlign.Center;
    public UIMargin Margin { get; set; } = UIMargin.FitToScreen;

    public bool Solid { get; set; } = false;
    private nint texture_ptr;

    protected Vector2 position = new Vector2();
    protected Context context;
    protected Rectangle rect;
    private UIOrientation orientation = UIOrientation.Vertical;
    private Vector2 end_of_line;
    private Vector2 start_of_line;

    public Element(Context context)
    {
        this.context = context;
        rect = new Rectangle(0, 0, 0, 0);
        // if (Align == UIAlign.Center)
        // {

        // }
        this.UpdateArrangement();
    }

    protected void UpdateArrangement()
    {
        // var old_center = new Vector2(position.X, position.Y);

        // Get list of ints that describe how much space each child needs
        var margins = new List<Vector2>();
        // if (this.Solid)
        // {
        //     // margins.Add(this.GetMargin());
        // }
        foreach (var child in Children)
        {
            Vector2 margin = child.GetMargin();
            margins.Add(margin);
        }

        // get total length of arrangement 
        var total_length = 0;
        // if (this.Solid)
        // {
        //     if (orientation == UIOrientation.Vertical)
        //     {
        //         total_length += (int)GetMargin.Y;
        //     }
        //     else
        //     {
        //         total_length += (int)margin.X;
        //     }
        // }
        foreach (var margin in margins)
        {
            if (orientation == UIOrientation.Vertical)
            {
                total_length += (int)margin.Y;
            }
            else
            {
                total_length += (int)margin.X;
            }
        }
        //Calculate start of line 
        //  if vertical centerx, centery-length/2
        // else centerx-length/2, centery 

        this.start_of_line = new Vector2();
        if (orientation == UIOrientation.Vertical)
        {
            start_of_line = new Vector2(position.X, position.Y - total_length / 2);
        }
        else
        {
            start_of_line = new Vector2(position.X - total_length / 2, position.Y);
        }

        //Calculate end of line 
        //  if vertical centerx, centery+length/2
        // else centerx+length/2, centery 

        this.end_of_line = new Vector2();
        if (orientation == UIOrientation.Vertical)
        {
            end_of_line = new Vector2(position.X, position.Y + total_length / 2);
        }
        else
        {
            end_of_line = new Vector2(position.X + total_length / 2, position.Y);
        }

        // for each child set preferred position 
        Vector2 temp = new Vector2(start_of_line.X, start_of_line.Y);
        if (this.Solid)
        {
            this.SetPreferedPosition(new Vector2(temp.X, temp.Y));
            if (this.orientation == UIOrientation.Vertical)
            {
                temp.Y += this.GetMargin().Y;
            }
            else
            {
                temp.X += this.GetMargin().X;
            }
        }
        foreach (var child in Children)
        {
            // if (child.HasChildren()) continue;
            child.SetPreferedPosition(new Vector2(temp.X, temp.Y));
            if (this.orientation == UIOrientation.Vertical)
            {
                temp.Y += child.GetMargin().Y;
            }
            else
            {
                temp.X += child.GetMargin().X;
            }
        }
        foreach (var child in Children)
        {
            child.UpdateArrangement();
        }
    }

    private bool HasChildren()
    {
        return Children.Count > 0;
    }

    private Element SetPreferedPosition(Vector2 vector2)
    {
        position = vector2;
        rect.X = (int)vector2.X - rect.Width / 2;
        rect.Y = (int)vector2.Y - rect.Height / 2;
        return this;
    }

    private Vector2 GetMargin()
    {
        return new Vector2(
            rect.Width,
            rect.Height
        );
    }

    public List<Element> Children { get; set; } = new List<Element>();


    public Element AddChild(Element child)
    {
        Children.Add(child);
        UpdateArrangement();
        return this;
    }

    public Element RemoveChild(Element child)
    {
        Children.Remove(child);
        UpdateArrangement();
        return this;
    }

    public IEnumerator<Element> GetEnumerator()
    {
        foreach (var child in Children)
        {
            yield return child;
            foreach (var descendant in child)
            {
                yield return descendant;
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public virtual void Draw() { }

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
        SDL.RenderLine(context.renderer, position.X - 10000, position.Y, position.X + 10000, position.Y);
        SDL.RenderLine(context.renderer, position.X, position.Y - 10000, position.X, position.Y + 10000);
    }

    public Element SetOrientation(UIOrientation orientation)
    {
        this.orientation = orientation;
        UpdateArrangement();
        return this;
    }

    public Element SetAlign(UIAlign center)
    {
        this.Align = center;
        if (Align == UIAlign.Center)
        {
            var window_size_check = SDL.GetWindowSize(context.window, out int width, out int height);
            SetPreferedPosition(new Vector2(width / 2, height / 2));
        }
        UpdateArrangement();
        return this;
    }

    public override string ToString()
    {
        var answer = $"- {position}";
        foreach (var item in Children)
        {
            answer += $"\n\t{item.ToString()}";
        }
        return answer;
    }

    public Element DebugPrintTree()
    {
        System.Console.WriteLine($"{this.ToString()}");
        return this;
    }
}
