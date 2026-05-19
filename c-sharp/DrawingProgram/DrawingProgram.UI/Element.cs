using System.Collections;
using System.Numerics;
using System.Security.Cryptography;
using SDL3;

namespace DrawingProgram.UI;

public class Element : IEnumerable<Element>
{
    public Context context;
    private Element parent;

    public Padding padding;
    public Margin margin;
    public Content content;


    public List<Element> Children { get; set; } = new List<Element>();

    public Element(Context context)
    {
        this.context = context;
        this.padding = new Padding();
        this.margin = new Margin();
        this.content = new Content();
        Update();
    }


    public Element Child(Element child)
    {
        child.SetParent(this);
        Children.Add(child);
        Update();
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

    public virtual void Update()
    {
        // If no parent, and UIMargin is fill
        //  - fill padding to window 
        // If UIMargin is Fit, the child element paddings have to be fit as well
        // But Current Padding can be extended to fit the child paddings  
        foreach (var child in Children)
        {
            child.Update();
        }
        List<Padding> children_padding = new List<Padding>();
        List<Margin> children_margin = new List<Margin>();
        foreach (var child in Children)
        {
            children_padding.Add(child.padding);
        }
        GetAllDescendantMargin(GetRoot(), children_margin);
        padding.Update(this);
        margin.Update(this, children_margin.ToArray());

    }

    private Element GetRoot()
    {
        if (parent == null)
        {
            return this;
        }
        return parent.GetRoot();
    }

    private void GetAllDescendantMargin(Element element, List<Margin> children_padding)
    {
        foreach (var child in element.Children)
        {
            children_padding.Add(child.margin);
            GetAllDescendantMargin(child, children_padding);
        }
    }

    public virtual void DebugDraw()
    {
        // SDL.SetRenderDrawColor(context.renderer, 255 / 2, 255, 255, 255 / 4);
        // //Rect
        // SDL.RenderLine(context.renderer, margin.Left, margin.Top, margin.Right, margin.Top);
        // SDL.RenderLine(context.renderer, margin.Right, margin.Top, margin.Right, margin.Bottom);
        // SDL.RenderLine(context.renderer, margin.Left, margin.Bottom, margin.Right, margin.Bottom);
        // SDL.RenderLine(context.renderer, margin.Left, margin.Top, margin.Left, margin.Bottom);
        // SDL.RenderLine(context.renderer, margin.Left, margin.Top, margin.Right, margin.Bottom);
        // SDL.RenderLine(context.renderer, margin.Right, margin.Top, margin.Left, margin.Bottom);
        // //Axis
        // SDL.RenderLine(context.renderer, center.X - 10000, center.Y, center.X + 10000, center.Y);
        // SDL.RenderLine(context.renderer, center.X, center.Y - 10000, center.X, center.Y + 10000);
        padding.DebugDraw(this);
        margin.DebugDraw(this);
    }


    public override string ToString()
    {
        var answer = $"- Element Children ({Children.Count}):";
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

    public Element SetAlign(UIAlign center)
    {
        return this;
    }

    public Element SetOrientation(UIOrientation horizontal)
    {
        this.padding.SetOrientation(horizontal);
        return this;
    }

    public object getParent()
    {
        return parent;
    }

    public Element SpawnAtCenter()
    {
        SDL.GetWindowSize(context.window, out var width, out var height);
        this.margin.actual_rect.X = width / 2;
        this.margin.actual_rect.Y = height / 2;
        foreach (var child in Children)
        {
            child.SpawnAtCenter();
        }
        return this;
    }

    public Element SpawnBelow()
    {
        SDL.GetWindowSize(context.window, out var width, out var height);
        this.margin.actual_rect.X = width / 2;
        this.margin.actual_rect.Y = (float)(height);
        foreach (var child in Children)
        {
            child.SpawnBelow();
        }
        return this;
    }

    public Element SetSpace(UISpace space)
    {
        this.padding.SetSpace(space);
        return this;
    }

}

public class Content
{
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