using System.Collections;
using System.Drawing;
using System.Numerics;
using System.Security.Cryptography;
using SDL3;

namespace DrawingProgram.UI;


public class Element : IEnumerable<Element>
{
    public Context context;
    private Element parent;
    public Layout padding;
    public Margin margin;
    public Content content;
    public Vector2 desired_size;

    public List<Element> Children { get; set; } = new List<Element>();

    public Action? ClickAction { get; set; }

    public Element(Context context)
    {
        this.context = context;
        this.padding = new Layout();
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

    internal void SetParent(Element element)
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
        foreach (var child in Children)
        {
            child.Draw();
        }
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
        // List<Layout> children_padding = new List<Layout>();
        // foreach (var child in Children)
        // {
        // children_padding.Add(child.padding);
        // }
        // padding.Update(this);

        List<Margin> children_margin = new List<Margin>();
        GetAllDescendantMargin(GetRoot(), children_margin);
        margin.Update(this, children_margin.ToArray());
        content.Update(margin);
    }

    public virtual void Measure()
    {
        foreach (var child in Children)
        {
            child.Measure();
        }

        if (padding.space == UISpace.Fit)
        {
            float width = 0;
            float height = 0;

            UIOrientation orientation = padding.orientation;
            if (padding.solid)
            {
                width += margin.shape_rect.Width;
                height += margin.shape_rect.Height;
            }
            foreach (var child in Children)
            {
                if (orientation == UIOrientation.Vertical)
                {
                    height += child.desired_size.Y;
                    width = Math.Max(width, child.desired_size.X);
                }
                else
                {
                    width += child.desired_size.X;
                    height = Math.Max(height, child.desired_size.Y);
                }
            }

            desired_size = new Vector2(width, height);
        }
        else
        {
            desired_size = Vector2.Zero;
        }
        // System.Console.WriteLine(desired_size);
    }

    public virtual void Arrange(RectangleF final_bounds, UIAlign alignment = UIAlign.Center)
    {
        this.padding.rect = final_bounds;

        if (padding.orientation == UIOrientation.Vertical)
        {
            var allignment_factor = (alignment == UIAlign.Center) ? 0 : (alignment == UIAlign.Left) ? -final_bounds.Width / 2 + this.margin.shape_rect.Width / 2 : final_bounds.Width / 2 - this.margin.shape_rect.Width / 2;
            this.padding.center = new Vector2(final_bounds.X + final_bounds.Width / 2 + allignment_factor, final_bounds.Y + final_bounds.Height / 2);
        }
        else
        {
            var allignment_factor = (alignment == UIAlign.Center) ? 0 : (alignment == UIAlign.Left) ? -final_bounds.Height / 2 + this.margin.shape_rect.Height / 2 : final_bounds.Height / 2 - this.margin.shape_rect.Height / 2;
            this.padding.center = new Vector2(final_bounds.X + final_bounds.Width / 2 + allignment_factor, final_bounds.Y + final_bounds.Height / 2);
        }

        float total_fit_size = 0;
        int fill_count = 0;

        foreach (var child in Children)
        {
            if (child.padding.space == UISpace.Fit)
                total_fit_size += (padding.orientation == UIOrientation.Vertical) ? child.desired_size.Y : child.desired_size.X;
            else
                fill_count++;
        }

        float available_space = (padding.orientation == UIOrientation.Vertical) ? final_bounds.Height : final_bounds.Width;

        float solid_main_size = 0;
        if (this.padding.solid)
        {
            solid_main_size = (padding.orientation == UIOrientation.Vertical) ? this.margin.shape_rect.Height : this.margin.shape_rect.Width;
        }

        float space_for_fill = Math.Max(0, available_space - solid_main_size - total_fit_size);
        float fill_length_per_child = fill_count > 0 ? space_for_fill / fill_count : 0;

        float current_offset = 0;
        float start_position_main = (padding.orientation == UIOrientation.Vertical) ? final_bounds.Y : final_bounds.X;

        if (this.padding.solid)
        {
            float child_cross_size = (padding.orientation == UIOrientation.Vertical) ? this.margin.shape_rect.Width :
                                     this.margin.shape_rect.Height;

            RectangleF child_bound;
            if (padding.orientation == UIOrientation.Vertical)
            {
                child_bound = new RectangleF(
                    padding.center.X - child_cross_size / 2,
                    start_position_main + current_offset,
                    child_cross_size,
                    solid_main_size
                );
                this.padding.center = new Vector2(child_bound.X + child_bound.Width / 2, child_bound.Y + child_bound.Height / 2);
                current_offset += solid_main_size;
            }
            else
            {
                child_bound = new RectangleF(
                    start_position_main + current_offset,
                    padding.center.Y - child_cross_size / 2,
                    solid_main_size,
                    child_cross_size
                );
                this.padding.center = new Vector2(child_bound.X + child_bound.Width / 2, child_bound.Y + child_bound.Height / 2);
                current_offset += solid_main_size;
            }
        }
        foreach (var child in Children)
        {
            float child_main_size = (child.padding.space == UISpace.Fill) ? fill_length_per_child :
                                    (padding.orientation == UIOrientation.Vertical) ? child.desired_size.Y :
                                    child.desired_size.X;

            float child_cross_size = (padding.orientation == UIOrientation.Vertical) ? final_bounds.Width :
                                     final_bounds.Height;
            // float align_factor = (padding.alignment == UIAlign.Center) ? 0 : (padding.alignment == UIAlign.Left) ? -child_cross_size / 2 : child_cross_size / 2;


            RectangleF child_bound;
            if (padding.orientation == UIOrientation.Vertical)
            {
                // child_bound = new RectangleF(
                // padding.center.X - child_cross_size / 2,
                // start_position_main + current_offset,
                // child_cross_size,
                // child_main_size
                // );
                child_bound = new RectangleF(
                    padding.center.X - child_cross_size / 2,
                    start_position_main + current_offset,
                    child_cross_size,
                    child_main_size
                );
                current_offset += child_main_size;
            }
            else
            {
                child_bound = new RectangleF(
                    start_position_main + current_offset,
                    padding.center.Y - child_cross_size / 2,
                    child_main_size,
                    child_cross_size
                );
                current_offset += child_main_size;
            }
            child.Arrange(child_bound, padding.alignment);
        }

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
        var answer = $"- Element Children ({Children.Count}) ({margin.actual_rect.ToString()}):";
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

    public virtual Element SetAlign(UIAlign center)
    {
        this.padding.SetAlign(center);
        return this;
    }

    public virtual Element SetOrientation(UIOrientation horizontal)
    {
        this.padding.SetOrientation(horizontal);
        return this;
    }

    public object getParent()
    {
        return parent;
    }

    public virtual Element SpawnAtCenter()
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

    public virtual Element SpawnBelow()
    {
        var random = new Random();
        // this.margin.AddVelocity(0, 1000);
        SDL.GetWindowSize(context.window, out var width, out var height);
        this.margin.actual_rect.X = random.Next(0, width);
        this.margin.actual_rect.Y = (float)(height);
        foreach (var child in Children)
        {
            child.SpawnBelow();
        }
        return this;
    }

    public virtual Element SetSpace(UISpace space)
    {
        this.padding.SetSpace(space);
        return this;
    }

    public void DrawDebugDesireSize(nint renderer)
    {
        // SDL.SetRenderDrawColor(renderer, 255, 0, 0, 255 / 4);

        // // //Rect
        // SDL.RenderLine(renderer, 0, 0, desired_size.X, 0);
        // SDL.RenderLine(renderer, desired_size.X, 0, desired_size.X, desired_size.Y);
        // SDL.RenderLine(renderer, 0, desired_size.Y, desired_size.X, desired_size.Y);
        // SDL.RenderLine(renderer, 0, 0, 0, desired_size.Y);
        // SDL.RenderLine(renderer, 0, 0, desired_size.X, desired_size.Y);
        // SDL.RenderLine(renderer, desired_size.X, 0, 0, desired_size.Y);
        // //Axis
        // SDL.SetRenderDrawColor(context.renderer, 255 / 2, 0, 0, 255 / 4);

        // SDL.RenderLine(element.context.renderer, center.X - 10000, center.Y, center.X + 10000, center.Y);
        // SDL.RenderLine(element.context.renderer, center.X, center.Y - 10000, center.X, center.Y + 10000);
    }

    /*

    */
    public virtual void HandleEvent(SDL.Event sdl_event)
    {
        // if event isnot mouse related, return 
        if (sdl_event.Type != (uint)SDL.EventType.MouseMotion && 
            sdl_event.Type != (uint)SDL.EventType.MouseButtonDown &&
            sdl_event.Type != (uint)SDL.EventType.MouseButtonUp)
        {
            return;
        }
        // if mouse doesn't intersect with margin, return 
        var mouse_position = SDL.GetMouseState(out var mouse_x, out var mouse_y);
        if (!padding.rect.Contains(mouse_x, mouse_y)) return;
        

        // if mouse click, check to see if it intersects with this element margin,
            // if solid, call click function, if it exists, return 
            // if has children, call HandleEvent on children, return
        if (sdl_event.Type == (uint)SDL.EventType.MouseButtonDown)
        {
            Console.WriteLine("hola");
            if (margin.actual_rect.Contains(mouse_x, mouse_y) && padding.solid)
            {
                if (ClickAction != null)
                {
                    ClickAction.Invoke();
                    return;
                }
                Console.WriteLine("No Action");
            }
            foreach (var child in Children)
            {
                child.HandleEvent(sdl_event);
            }
        }
        

    }

    public virtual Element SetClickAction(Action value)
    {
        this.ClickAction = value;
        return this;
    }
}

