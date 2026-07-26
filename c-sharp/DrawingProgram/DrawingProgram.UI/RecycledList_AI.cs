using System;
using System.Drawing;
using System.Numerics;
using SDL3;

namespace DrawingProgram.UI;

// AI Draft 
public class RecycledList_AI : Element
{
    public float ScrollOffset { get; set; } = 0f;
    public float MaxScrollOffset { get; private set; } = 0f;
    public bool EnableClipping { get; set; } = false;

    // --- Virtualization Properties ---
    public int ItemCount { get; set; } = 0;
    public float ItemSize { get; set; } = 30f; // Fixed size on the main axis
    public Func<Context, Element> OnCreateElement { get; set; }
    public Action<Element, int> OnUpdateElement { get; set; }
    public int FitElementCount { get; set; } = 10; // If > 0, limits the size in Fit mode
    // ---------------------------------

    public RecycledList_AI(Context context) : base(context)
    {
    }

    public void Scroll(float delta)
    {
        ScrollOffset += delta;
        ScrollOffset = Math.Clamp(ScrollOffset, 0, MaxScrollOffset);
    }

    public override void Draw()
    {
        Update();
        
        bool clippingEnabled = EnableClipping && padding.rect.Width > 0 && padding.rect.Height > 0;
        
        if (clippingEnabled)
        {
            SDL.Rect clipRect = new SDL.Rect
            {
                X = (int)padding.rect.X,
                Y = (int)padding.rect.Y,
                W = (int)padding.rect.Width,
                H = (int)padding.rect.Height
            };
            SDL.SetRenderClipRect(context.renderer, ref clipRect);
        }

        foreach (var child in Children)
        {
            // Only draw children that intersect with our rect to save rendering time
            if (!EnableClipping || padding.rect.IntersectsWith(child.padding.rect))
            {
                child.Draw();
            }
        }

        if (clippingEnabled)
        {
            SDL.SetRenderClipRect(context.renderer, IntPtr.Zero);
        }
    }

    public override void Measure()
    {
        if (Children.Count == 0 && OnCreateElement != null)
        {
            var dummy = OnCreateElement(context);
            dummy.SetParent(this);
            Children.Add(dummy);
            if (OnUpdateElement != null && ItemCount > 0)
            {
                OnUpdateElement(dummy, 0);
            }
        }

        // For a recycled list, desired size on the main axis could be ItemCount * ItemSize,
        // but typically it just expands to Fit or Fill. We will let the base handle cross-axis size,
        // but set our main axis desired size to the total virtual size.
        base.Measure();
        
        if (padding.space == UISpace.Fit)
        {
            int countToUse = FitElementCount > 0 ? FitElementCount : ItemCount;
            if (padding.orientation == UIOrientation.Vertical)
                desired_size.Y = countToUse * ItemSize;
            else
                desired_size.X = countToUse * ItemSize;
        }
    }

    public override void Arrange(RectangleF final_bounds, UIAlign alignment = UIAlign.Center)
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

        float available_space = (padding.orientation == UIOrientation.Vertical) ? final_bounds.Height : final_bounds.Width;
        float total_content_size = ItemCount * ItemSize;
        MaxScrollOffset = Math.Max(0, total_content_size - available_space);
        ScrollOffset = Math.Clamp(ScrollOffset, 0, MaxScrollOffset);

        // 1. Ensure we have exactly enough UI elements to cover the visible area
        if (OnCreateElement != null)
        {
            int visibleCount = (int)Math.Ceiling(available_space / ItemSize) - 1; // +1 for partial scroll overlap
            visibleCount = Math.Min(visibleCount, ItemCount); // Don't create more than we have
            
            while (Children.Count < visibleCount)
            {
                var newChild = OnCreateElement(context);
                newChild.SetParent(this);
                Children.Add(newChild);
            }
            while (Children.Count > visibleCount)
            {
                Children.RemoveAt(Children.Count - 1);
            }
        }

        // 2. Map virtual items to physical UI elements based on ScrollOffset
        int startIndex = (int)(ScrollOffset / ItemSize);
        float startOffset = -(ScrollOffset % ItemSize); 
        float start_position_main = (padding.orientation == UIOrientation.Vertical) ? final_bounds.Y : final_bounds.X;

        for (int i = 0; i < Children.Count; i++)
        {
            var child = Children[i];
            int dataIndex = startIndex + i;

            if (dataIndex < ItemCount && OnUpdateElement != null)
            {
                OnUpdateElement(child, dataIndex);
                child.Measure(); // Re-measure since content changed
            }

            float child_cross_size = (padding.orientation == UIOrientation.Vertical) ? final_bounds.Width : final_bounds.Height;
            float current_position = start_position_main + startOffset + (i * ItemSize);

            RectangleF child_bound;
            if (padding.orientation == UIOrientation.Vertical)
            {
                child_bound = new RectangleF(
                    padding.center.X - child_cross_size / 2,
                    current_position,
                    child_cross_size,
                    ItemSize
                );
            }
            else
            {
                child_bound = new RectangleF(
                    current_position,
                    padding.center.Y - child_cross_size / 2,
                    ItemSize,
                    child_cross_size
                );
            }
            
            // Shift elements out of view if they represent data past the end of the list
            if (dataIndex >= ItemCount)
            {
                child_bound = new RectangleF(-10000, -10000, 0, 0); 
            }
            else if (!EnableClipping) 
            {
                // If clipping is disabled, shrink items that cross the boundary so they don't bleed
                if (padding.orientation == UIOrientation.Vertical)
                {
                    if (child_bound.Top < final_bounds.Top)
                    {
                        float diff = final_bounds.Top - child_bound.Top;
                        child_bound.Y = final_bounds.Top;
                        child_bound.Height = Math.Max(0, child_bound.Height - diff);
                    }
                    if (child_bound.Bottom > final_bounds.Bottom)
                    {
                        float diff = child_bound.Bottom - final_bounds.Bottom;
                        child_bound.Height = Math.Max(0, child_bound.Height - diff);
                    }
                }
                else
                {
                    if (child_bound.Left < final_bounds.Left)
                    {
                        float diff = final_bounds.Left - child_bound.Left;
                        child_bound.X = final_bounds.Left;
                        child_bound.Width = Math.Max(0, child_bound.Width - diff);
                    }
                    if (child_bound.Right > final_bounds.Right)
                    {
                        float diff = child_bound.Right - final_bounds.Right;
                        child_bound.Width = Math.Max(0, child_bound.Width - diff);
                    }
                }
                
                if (child_bound.Width <= 0 || child_bound.Height <= 0)
                {
                    child_bound = new RectangleF(-10000, -10000, 0, 0); 
                }
            }

            child.Arrange(child_bound, padding.alignment);
            
            // Force the element's shape to shrink so it doesn't bleed out of the squished padding bounds
            if (!EnableClipping)
            {
                if (padding.orientation == UIOrientation.Vertical)
                {
                    float v = Math.Min(child.margin.shape_rect.Height, child_bound.Height);
                    child.margin.shape_rect.Height = v;
                    child.margin.shape_rect.Width = Math.Min(child.margin.shape_rect.Width, child_bound.Width);
                    // Adjust center so it doesn't shift unexpectedly while squishing
                    if (child_bound.Top < final_bounds.Top)
                    {
                        child.padding.center.Y = final_bounds.Top + child.margin.shape_rect.Height / 2;
                    }
                    else if (child_bound.Bottom > final_bounds.Bottom)
                    {
                        child.padding.center.Y = final_bounds.Bottom - child.margin.shape_rect.Height / 2;
                    }
                }
                else
                {
                    child.margin.shape_rect.Width = Math.Min(child.margin.shape_rect.Width, child_bound.Width);
                    if (child_bound.Left < final_bounds.Left)
                    {
                        child.padding.center.X = final_bounds.Left + child.margin.shape_rect.Width / 2;
                    }
                    else if (child_bound.Right > final_bounds.Right)
                    {
                        child.padding.center.X = final_bounds.Right - child.margin.shape_rect.Width / 2;
                    }
                }
            }
        }
    }

    public RecycledList_AI SetFitElementCount(int v)
    {
        this.FitElementCount = v;
        return this;
    }
}
