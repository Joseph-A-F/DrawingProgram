using System.Drawing;
using System.Numerics;

using SDL3;

namespace DrawingProgram;

class Pen
{
    private Color color = Color.Black;
    private Stroke stroke = new Stroke();
    private float max_thickness = 10.0f;

    public void Down(Canvas canvas, SDL.PenAxisEvent pAxis)
    {
        stroke.Push(pAxis);
    }

    public void Up(nint renderer, Canvas canvas, SDL.PenAxisEvent pAxis)
    {
        stroke.Push(pAxis);
        var stroke_data = stroke.Pop();
        RenderStroke(renderer, canvas, stroke_data);
    }

    public void RenderStroke(nint renderer, Canvas canvas, List<Stroke.Point> points)
    {
        if (points.Count < 2) return;

        //Creating boundary of the stroke for creating the texture 
        Vector2 position_1 = points[0].position;

        Vector2 window_box_point_1 = new Vector2(position_1.X, position_1.Y);
        Vector2 window_box_point_2 = new Vector2(position_1.X, position_1.Y);
        Vector2 texture_start = new Vector2(position_1.X, position_1.Y);
        {
            if (texture_start.X > window_box_point_2.X
                && texture_start.Y > window_box_point_2.Y)
            {
                texture_start = new Vector2(window_box_point_2.X, window_box_point_2.Y);
            }

        }

        foreach (var point in points)
        {
            if (point.position.X < window_box_point_1.X)
            {
                window_box_point_1.X = point.position.X - max_thickness;
            }
            if (point.position.Y < window_box_point_1.Y)
            {
                window_box_point_1.Y = point.position.Y - max_thickness;
            }
            if (point.position.X > window_box_point_2.X)
            {
                window_box_point_2.X = point.position.X + max_thickness;
            }
            if (point.position.Y > window_box_point_2.Y)
            {
                window_box_point_2.Y = point.position.Y + max_thickness;
            }
        }

        //reference
        Vector2 stroke_dimensions = window_box_point_2 - window_box_point_1;

        int window_width = (int)stroke_dimensions.X;
        int window_height = (int)stroke_dimensions.Y;

        var stroke_texture = SDL.CreateTexture(renderer,
                                               SDL.PixelFormat.RGBA8888,
                                               SDL.TextureAccess.Target,
                                               window_width,
                                               window_height);


        SDL.SetRenderTarget(renderer, stroke_texture);
        SDL.SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);

        for (int i = 0; i < points.Count - 1; i++)
        {
            var p1 = points[i];
            var p2 = points[i + 1];

            var point_1_position = points[i].position;
            var point_2_position = points[i + 1].position;



            float scale = (float)Math.Pow(Math.E, -1 * canvas.FrameScale);

            float thickness_1 = (max_thickness * (float)p1.pressure) / scale;
            float thickness_2 = (max_thickness * (float)p2.pressure) / scale;

            float delta_x = point_2_position.X - point_1_position.X;
            float delta_y = point_2_position.Y - point_1_position.Y;
            float distance = (float)Math.Sqrt(delta_x * delta_x + delta_y * delta_y);

            int steps = Math.Max(1, (int)(distance * 2)); // half pixel

            for (int step = 0; step <= steps; step++)
            {
                float time = (float)step / steps;
                float current_x = point_1_position.X + delta_x * time;
                float current_y = point_1_position.Y + delta_y * time;
                float current_thickness = thickness_1 + (thickness_2 - thickness_1) * time;

                if (current_thickness > 1.0f)
                {
                    var rect = new SDL.FRect
                    {
                        X = texture_start.X - current_x - current_thickness / 2,
                        Y = texture_start.X - current_y - current_thickness / 2,
                        W = current_thickness,
                        H = current_thickness
                    };
                    SDL.RenderFillRect(renderer, ref rect);
                }
            }
        }
        SDL.SetRenderTarget(renderer, nint.Zero);
        canvas.Paste(
            renderer,
            stroke_texture,
            texture_start,
            stroke_dimensions
        );
        SDL.DestroyTexture(stroke_texture);
    }

    public void Render(nint renderer)
    {
        var points = stroke.Points;
        if (points.Count < 2) return;

        SDL.SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);

        for (int i = 0; i < points.Count - 1; i++)
        {
            var p1 = points[i];
            var p2 = points[i + 1];

            SDL.RenderLine(renderer, p1.position.X, p1.position.Y, p2.position.X, p2.position.Y);

            float thickness = max_thickness * (float)p2.pressure;
            if (thickness > 1.0f)
            {
                var rect = new SDL.FRect
                {
                    X = p2.position.X - thickness / 2,
                    Y = p2.position.Y - thickness / 2,
                    W = thickness,
                    H = thickness
                };
                SDL.RenderFillRect(renderer, ref rect);
            }
        }
    }
}
