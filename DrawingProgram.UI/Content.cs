using System.Drawing;
using System.Numerics;

namespace DrawingProgram.UI;

public class Content
{
    // Rect For the actual content of the object 
    public RectangleF rect;

    public Content()
    {

    }

    public void Update(Margin margin)
    {
        var target_center = new Vector2
        {
            X = margin.actual_rect.X + (margin.actual_rect.Width / 2),
            Y = margin.actual_rect.Y + (margin.actual_rect.Height / 2),
        };

        

    }

}
