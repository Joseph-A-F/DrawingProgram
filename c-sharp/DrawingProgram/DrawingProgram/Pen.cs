using System.Drawing;
using System.Numerics;

using SDL3;

namespace DrawingProgram;

class Pen
{
    private Color color = Color.Black;
    private Stroke stroke = new Stroke();
    private float max_thickness = 40.0f;
    private bool down = false;
    private bool pen_settings_changed = false;
    private SDL.BlendMode eraser_blend_mode;

    public Pen()
    {
        eraser_blend_mode = SDL.ComposeCustomBlendMode(
            SDL.BlendFactor.Zero,
            SDL.BlendFactor.OneMinusSrcAlpha,
            SDL.BlendOperation.Add,
            SDL.BlendFactor.Zero,
            SDL.BlendFactor.OneMinusSrcAlpha,
            SDL.BlendOperation.Add
        );
    }

    public bool IsEraser { get; set; } = false;

    public void Down(SDL.PenAxisEvent penAxis)
    {
        // Console.WriteLine($"PenAxis: {penAxis.X}, {penAxis.Y}, {penAxis.PenState}");
        if (penAxis.PenState.HasFlag(SDL.PenInputFlags.Down))
        {
            this.down = true;
            stroke.Push(penAxis);
        }
    }
    public void Down(SDL.PenMotionEvent penMotion)
    {
        // Console.WriteLine($"PenMotion: {penMotion.X}, {penMotion.Y}, {penMotion.PenState}");
        if (penMotion.PenState.HasFlag(SDL.PenInputFlags.Down))
        {
            this.down = true;
            stroke.Push(penMotion);
        }
    }

    public void Down(SDL.MouseMotionEvent motion)
    {
        System.Console.WriteLine($"MouseMotion: {motion.X}, {motion.Y}");
        if (SDL.GetMouseState(out _, out _) == SDL.MouseButtonFlags.Left)
        {
            this.down = true;
            stroke.Push(motion);
        }
    }
    public void Up(nint renderer, CanvasLayer canvas, SDL.PenAxisEvent pAxis)
    {
        this.down = false;
        stroke.Push(pAxis);
        var stroke_data = stroke.Pop();
        RenderStroke(renderer, canvas, stroke_data);
        System.Console.WriteLine("Pen Up");
    }

    public void RenderStroke(nint renderer, CanvasLayer canvas, List<Stroke.Point> points)
    {
        if (points.Count < 2) return;

        //Creating boundary of the stroke for creating the texture
        Vector2 min_bounds = new Vector2(points[0].position.X, points[0].position.Y);
        Vector2 max_bounds = new Vector2(points[0].position.X, points[0].position.Y);

        foreach (var point in points)
        {
            min_bounds.X = Math.Min(min_bounds.X, point.position.X - max_thickness);
            min_bounds.Y = Math.Min(min_bounds.Y, point.position.Y - max_thickness);
            max_bounds.X = Math.Max(max_bounds.X, point.position.X + max_thickness);
            max_bounds.Y = Math.Max(max_bounds.Y, point.position.Y + max_thickness);
        }

        Vector2 stroke_dimensions = max_bounds - min_bounds;
        Vector2 texture_start = min_bounds;

        int window_width = (int)Math.Ceiling(stroke_dimensions.X);
        int window_height = (int)Math.Ceiling(stroke_dimensions.Y);

        var stroke_texture = SDL.CreateTexture(renderer,
                                               SDL.PixelFormat.RGBA8888,
                                               SDL.TextureAccess.Target,
                                               window_width,
                                               window_height);

        SDL.SetRenderTarget(renderer, stroke_texture);
        SDL.SetTextureBlendMode(stroke_texture, SDL.BlendMode.Blend);
        SDL.SetRenderDrawColor(renderer, 0, 0, 0, 0);
        SDL.RenderClear(renderer);

        SDL.SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);

        for (int i = 0; i < points.Count - 1; i++)
        {
            var p1 = points[i];
            var p2 = points[i + 1];

            var point_1_position = points[i].position;
            var point_2_position = points[i + 1].position;

            float thickness_1 = max_thickness * (float)p1.pressure;
            float thickness_2 = max_thickness * (float)p2.pressure;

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
                        X = current_x - texture_start.X - current_thickness / 2,
                        Y = current_y - texture_start.Y - current_thickness / 2,
                        W = current_thickness,
                        H = current_thickness
                    };
                    SDL.RenderFillRect(renderer, ref rect);
                }
            }
        }

        SDL.SetRenderTarget(renderer, nint.Zero);

        canvas.PasteTexture(
            renderer,
            stroke_texture,
            texture_start,
            stroke_dimensions,
            IsEraser
        );

        SDL.DestroyTexture(stroke_texture);

        this.down = false;
    }

    public bool IsDown()
    {
        return down;
    }

    public void Render(nint renderer)
    {
        var points = stroke.Points;
        if (points.Count < 2) return;

        SDL.SetRenderDrawColor(renderer, color.R, color.G, color.B, color.A);
        if (IsEraser)
        {
            System.Console.WriteLine("Should be White");
            SDL.SetRenderDrawColor(renderer, 255, 255, 255, color.A);
        }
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

    public void ThicknessMove(int v)
    {
        this.pen_settings_changed = true;
        max_thickness += v;
        if (max_thickness < 0.0f) max_thickness = 0.0f;
    }
}
