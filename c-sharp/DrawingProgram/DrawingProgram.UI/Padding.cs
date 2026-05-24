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

    // public void Update(Element parent)
    // {
    // var no_children = new Padding[0];
    // Update(parent, no_children);
    // }

    public void Update(Element element)
    {

        // Factors :
        // If Allignment is Left Aligned, Center or Right Aligned 
        // If Space Full or Filled 

        // List<Element> children = element.Children;

        // // Calc Window Bounds 

        // SDL.GetWindowSize(element.context.window, out int w, out int h);
        // Vector2 window_bounds = new Vector2(
        //     w,
        //     h
        // );

        // // if space full
        // if (space == UISpace.Fill)
        // {
        //     this.FitToRect(new RectangleF()
        //     {
        //         X = 0,
        //         Y = 0,
        //         Width = window_bounds.X,
        //         Height = window_bounds.Y
        //     }
        //     );
        // }
        // else
        // {
        //     // if space fit 
        //     this.FitToRect(new RectangleF(
        //         0,
        //         0,
        //         element.margin.shape_rect.Width,
        //         element.margin.shape_rect.Height
        //     ));
        // }
        // // Children that are space == fill would already be either width 100% or height 100% at this point 
        // // parent.margin would be zero unless explicitly defined 

        // // Factors :
        // // If Allignment is Left Aligned, Center or Right Aligned 

        // //What would be the height or width of the filled children? 


        // var fit_length = 0;
        // var fill_count = 0;
        // foreach (var child in children)
        // {
        //     if (child.padding.space == UISpace.Fit)
        //     {
        //         // Vertical 
        //         if (orientation == UIOrientation.Vertical)
        //         {
        //             fit_length += (int)child.padding.rect.Height;
        //         }
        //         // Horizontal 
        //         else
        //         {
        //             fit_length += (int)child.padding.rect.Width;
        //         }
        //     }
        //     else
        //     {
        //         fill_count++;
        //     }
        // }
        // // TODO Handle fill elements 
        // int total_length;
        // if (orientation == UIOrientation.Vertical)
        // {
        //     total_length = (int)rect.Height;
        // }
        // else
        // {
        //     total_length = (int)rect.Width;
        // }

        // int fill_length;

        // if (fill_count > 0)
        // {
        //     fill_length = total_length / fill_count;
        // }
        // else
        // {
        //     fill_length = 0;
        // }

        // // Change Height or Width of the fill elements in the children 

        // foreach (var child in children)
        // {
        //     if (child.padding.space != UISpace.Fill)
        //     {
        //         continue;
        //     }
        //     // Vertical
        //     if (orientation == UIOrientation.Vertical)
        //     {
        //         child.padding.FitToRect(new RectangleF()
        //         {
        //             X = rect.X,
        //             Y = rect.Y + total_length - fill_length,
        //             Width = rect.Width,
        //             Height = fill_length
        //         }
        //         );
        //     }
        //     else
        //     {
        //         child.padding.FitToRect(new RectangleF()
        //         {
        //             X = rect.X + total_length - fill_length,
        //             Y = rect.Y,
        //             Width = fill_length,
        //             Height = rect.Height
        //         });
        //     }
        // }

        // // Now everything *should* be properly sized 

        // // Now time to define the actual axis that the children elements will be on 

        // // Where would the layout start 
        // Vector2 layout_start = new Vector2();
        // if (orientation == UIOrientation.Vertical)
        // {
        //     layout_start.X = center.X;
        //     layout_start.Y = center.Y - fit_length / 2;
        // }
        // else
        // {
        //     layout_start.X = center.X - fit_length / 2;
        //     layout_start.Y = center.Y;
        // }


        // // If layout start is out of bounds 
        // if (layout_start.X < 0) layout_start.X = 0;
        // if (layout_start.X > window_bounds.X) layout_start.X = window_bounds.X - fit_length;
        // if (layout_start.Y < 0) layout_start.Y = 0;
        // if (layout_start.Y > window_bounds.Y) layout_start.Y = window_bounds.Y - fit_length;

        // // offset would only need to be determined by height or width because it's been defined already 
        // int offset = 0;
        // foreach (var child in children)
        // {
        //     if (orientation == UIOrientation.Vertical)
        //     {
        //         var new_rect = new RectangleF()
        //         {
        //             X = layout_start.X,
        //             Y = layout_start.Y + child.padding.rect.Height + offset,
        //             Width = child.padding.rect.Width,
        //             Height = child.padding.rect.Height
        //         };
        //         child.padding.FitToRect(new_rect);
        //         //Move the children of element recursively so that they are alligned correctly 
        //         child.padding.MoveChildren(
        //             new Vector2(
        //                 layout_start.X,
        //                 layout_start.Y + child.padding.rect.Height + offset
        //             ),
        //             child.Children);

        //         offset += (int)child.padding.rect.Height;
        //     }
        //     else
        //     {
        //         var new_rect = new RectangleF()
        //         {
        //             X = layout_start.X + child.padding.rect.Width + offset,
        //             Y = layout_start.Y,
        //             Width = child.padding.rect.Width,
        //             Height = child.padding.rect.Height
        //         };
        //         child.padding.FitToRect(new_rect);
        //         offset += (int)child.padding.rect.Width;
        //     }
        // }





        // After allignment if the parent is spaced fit, the rect should be redefined to fit all children
        // If this means that the parent would be out of bounds, the parent and it's children have to be moved 

        // Brain hurt... 







        // OLD IMPLEMENTATION
        // // if the function is at this point, we're just handling the child positions now 
        // // Calculating height for children that need to fill
        // // height for fill = padding.height
        // var height_for_fill = this.rect.Height;
        // // width for fill = padding.height
        // var width_for_fill = this.rect.Width;
        // var length = 0;
        // var fill_count = 0;
        // // if parent element is solid
        // //     height for fill -= parent.margin.height
        // //     width for fill -= parent.margin.width
        // if (solid)
        // {
        //     height_for_fill -= element.margin.shape_rect.Height;
        //     width_for_fill -= element.margin.shape_rect.Width;
        //     length += (int)element.margin.shape_rect.Height;
        // }
        // // for each child:
        // //     if child is supposed to fill:
        // // height for fill -= child.margin.height

        // // width for fill -= child.margin.width
        // foreach (var child in element.Children)
        // {
        //     if (child.padding.space == UISpace.Fit)
        //     {
        //         height_for_fill -= child.margin.shape_rect.Height;
        //         width_for_fill -= child.margin.shape_rect.Width;
        //         length += (int)child.margin.shape_rect.Height;

        //     }
        //     else
        //     {
        //         fill_count++;
        //     }
        // }
        // if (fill_count > 0)
        // {
        //     if (this.alignment == UIOrientation.Vertical)
        //     {
        //         length = (int)rect.Height;
        //     }
        //     else
        //     {
        //         length = (int)rect.Width;
        //     }
        // }
        // Vector2 layout_start = new Vector2();
        // if (alignment == UIOrientation.Vertical)
        // {
        //     layout_start.X = center.X;
        //     layout_start.Y = center.Y - length / 2;
        // }
        // else
        // {
        //     layout_start.X = center.X - length / 2;
        //     layout_start.Y = center.Y;
        // }
        // //Window Borders
        // if (layout_start.X < 0)
        // {
        //     layout_start.X = 0;
        // }
        // if (layout_start.Y < 0)
        // {
        //     layout_start.Y = 0;
        // }
        // System.Console.WriteLine($"layout length  {length}");

        // float current_offset = 0;
        // if (solid)
        // {
        //     System.Console.WriteLine($"start to {layout_start}");
        //     float parent_width = element.margin.shape_rect.Width;
        //     float parent_height = element.margin.shape_rect.Height;
        //     if (element.padding.space == UISpace.Fill)
        //     {
        //         if (this.alignment == UIOrientation.Vertical)
        //         {
        //             parent_height = height_for_fill;
        //         }
        //         else
        //         {
        //             parent_width = width_for_fill;
        //         }
        //     }

        //     RectangleF new_rect;
        //     if (this.alignment == UIOrientation.Vertical)
        //     {
        //         new_rect = new RectangleF
        //         (
        //             layout_start.X - parent_width / 2,
        //             layout_start.Y + current_offset,
        //             parent_width,
        //             parent_height
        //         );
        //         current_offset += parent_height;
        //     }
        //     else
        //     {
        //         new_rect = new RectangleF(
        //             layout_start.X + current_offset,
        //             layout_start.Y - parent_height / 2,
        //             parent_width,
        //             parent_height
        //         );
        //         current_offset += parent_width;
        //     }
        //     if (new_rect.X < 0)
        //     {
        //         new_rect.X = 0;
        //     }
        //     if (new_rect.Y < 0)
        //     {
        //         new_rect.Y = 0;
        //     }
        //     FitToRect(new_rect);
        //     System.Console.WriteLine($"parent to {new_rect}");
        // }
        // foreach (var child in element.Children)
        // {
        //     float child_width = child.margin.shape_rect.Width;
        //     float child_height = child.margin.shape_rect.Height;
        //     if (child.padding.space == UISpace.Fill)
        //     {
        //         if (this.alignment == UIOrientation.Vertical)
        //         {
        //             child_height = height_for_fill;
        //         }
        //         else
        //         {
        //             child_width = width_for_fill;
        //         }
        //     }

        //     RectangleF new_rect;
        //     if (this.alignment == UIOrientation.Vertical)
        //     {
        //         new_rect = new RectangleF
        //         (
        //             layout_start.X - child_width / 2,
        //             layout_start.Y + current_offset,
        //             child_width,
        //             child_height
        //         );
        //         current_offset += child_height;
        //     }
        //     else
        //     {
        //         new_rect = new RectangleF(
        //             layout_start.X + current_offset,
        //             layout_start.Y - child_height / 2,
        //             child_width,
        //             child_height
        //         );
        //         current_offset += child_width;
        //     }
        //     if (new_rect.X < 0)
        //     {
        //         new_rect.X = 0;
        //     }
        //     if (new_rect.Y < 0)
        //     {
        //         new_rect.Y = 0;
        //     }
        //     child.padding.FitToRect(new_rect);
        //     child.margin.shape_rect = new_rect;
        // }
        // float length_of_axis = 0;
        // if (solid)
        // {
        //     if (this.alignment == UIOrientation.Vertical)
        //     {

        //         length_of_axis += this.rect.Height;
        //     }
        //     else
        //     {
        //         length_of_axis += this.rect.Width;
        //     }
        // }
        // foreach (var child in element)
        // {
        //     // System.Console.WriteLine($"Child: {child.ToString()}");
        //     if (this.alignment == UIOrientation.Vertical)
        //     {
        //         length_of_axis += child.padding.rect.Height;
        //     }
        //     else
        //     {
        //         length_of_axis += child.padding.rect.Width;
        //     }
        // }
        // // System.Console.WriteLine($"Space For Each Child: {space_for_each_child.ToString()}");
        // // System.Console.WriteLine($"Length of Axis: {length_of_axis}");

        // // get start of position
        // Vector2 start_of_axis = new Vector2();
        // // System.Console.WriteLine($"center{center.ToString()}");
        // if (alignment == UIOrientation.Vertical)
        // {
        //     start_of_axis.X = center.X;
        //     start_of_axis.Y = center.Y - length_of_axis / 2;
        // }
        // else
        // {
        //     start_of_axis.X = center.X - length_of_axis / 2;
        //     start_of_axis.Y = center.Y;
        // }
        // System.Console.WriteLine("length of axis: {0}", length_of_axis.ToString());
        // System.Console.WriteLine("start of axis: {0}", start_of_axis.ToString());
        // // System.Console.WriteLine);
        // Vector2 end_of_axis = new Vector2(
        //     start_of_axis.X + length_of_axis,
        //     start_of_axis.Y + length_of_axis
        // );
        // // time to place child padding
        // //         for each child:
        // //             child.padding.FitToRect(rect)
        // //             child.padding.SetPosition(tempo position)
        // Vector2 temp_center_pos = new Vector2(
        //     start_of_axis.X,
        //     start_of_axis.Y
        // );
        // foreach (var child in element.Children)
        // {
        //     if (child.padding.space == UISpace.Fit)
        //     {
        //         RectangleF new_rect = new(
        //         temp_center_pos.X - child.padding.rect.Width / 2,
        //         temp_center_pos.Y - child.padding.rect.Height / 2,
        //         child.padding.rect.Width,
        //         child.padding.rect.Height
        //     );
        //         child.padding.FitToRect(new_rect);
        //         System.Console.WriteLine("new rect: {0}", new_rect.ToString());

        //         if (this.alignment == UIOrientation.Vertical)
        //         {
        //             temp_center_pos.Y += child.padding.rect.Height;
        //         }
        //         else
        //         {
        //             temp_center_pos.X += child.padding.rect.Width;
        //         }
        //     }
        //     if (child.padding.space == UISpace.Fill && child.padding.alignment == UIOrientation.Vertical)
        //     {
        //         child.padding.FitToRect(new RectangleF
        //     (
        //         temp_center_pos.X - child.padding.rect.Width / 2,
        //         temp_center_pos.Y - height_for_fill / 2,
        //         child.padding.rect.Width,
        //         height_for_fill
        //     ));
        //         temp_center_pos.Y += child.padding.rect.Height;

        //     }
        //     System.Console.WriteLine($"Temp Center Pos: {temp_center_pos}");
        // }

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