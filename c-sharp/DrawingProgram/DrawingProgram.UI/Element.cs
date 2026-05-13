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

    protected Vector2 center = new Vector2();
    protected Context context;
    protected Rectangle margin;
    protected Rectangle padding;
    private UIOrientation orientation = UIOrientation.Vertical;
    private Vector2 end_of_line;
    private Vector2 start_of_line;
    private Element parent;

    public Element(Context context)
    {
        this.context = context;
        margin = new Rectangle(0, 0, 0, 0);
        padding = new Rectangle(0, 0, 0, 0);
        // if (Align == UIAlign.Center)
        // {

        // }
        this.UpdateArrangement();
    }

    protected void UpdateArrangement()
    {
        // var old_center = new Vector2(position.X, position.Y);
        if (Align == UIAlign.Center && this.parent == null)
        {
            var window_size_check = SDL.GetWindowSize(context.window, out int width, out int height);
            SetPreferedPosition(new Vector2(width / 2, height / 2));
        }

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
            start_of_line = new Vector2(center.X, center.Y - total_length / 2);
        }
        else
        {
            start_of_line = new Vector2(center.X - total_length / 2, center.Y);
        }

        //Calculate end of line 
        //  if vertical centerx, centery+length/2
        // else centerx+length/2, centery 

        this.end_of_line = new Vector2();
        if (orientation == UIOrientation.Vertical)
        {
            end_of_line = new Vector2(center.X, center.Y + total_length / 2);
        }
        else
        {
            end_of_line = new Vector2(center.X + total_length / 2, center.Y);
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
        center = vector2;
        margin.X = (int)vector2.X - margin.Width / 2;
        margin.Y = (int)vector2.Y - margin.Height / 2;
        return this;
    }

    private Vector2 GetMargin()
    {
        return new Vector2(
            margin.Width,
            margin.Height
        );
    }

    public List<Element> Children { get; set; } = new List<Element>();


    public Element Child(Element child)
    {
        child.SetParent(this);
        Children.Add(child);
        UpdateArrangement();
        return this;
    }

    private void SetParent(Element element)
    {
        this.parent = element;
        // throw new NotImplementedException();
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

    public virtual void Draw()
    {
        Update();
    }

    private void Update()
    {
        UpdateArrangement();
    }

    public virtual void DebugDraw()
    {
        SDL.SetRenderDrawColor(context.renderer, 255 / 2, 255, 255, 255 / 4);
        //Rect
        SDL.RenderLine(context.renderer, margin.Left, margin.Top, margin.Right, margin.Top);
        SDL.RenderLine(context.renderer, margin.Right, margin.Top, margin.Right, margin.Bottom);
        SDL.RenderLine(context.renderer, margin.Left, margin.Bottom, margin.Right, margin.Bottom);
        SDL.RenderLine(context.renderer, margin.Left, margin.Top, margin.Left, margin.Bottom);
        SDL.RenderLine(context.renderer, margin.Left, margin.Top, margin.Right, margin.Bottom);
        SDL.RenderLine(context.renderer, margin.Right, margin.Top, margin.Left, margin.Bottom);
        //Axis
        SDL.RenderLine(context.renderer, center.X - 10000, center.Y, center.X + 10000, center.Y);
        SDL.RenderLine(context.renderer, center.X, center.Y - 10000, center.X, center.Y + 10000);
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

        UpdateArrangement();
        return this;
    }

    public override string ToString()
    {
        var answer = $"- {center}";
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