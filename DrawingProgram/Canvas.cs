using System.Numerics;

using SDL3;

namespace DrawingProgram;

// Should make it white by default for now 
class Canvas
{
    private Vector2 frame_position = new Vector2(0, 0);
    private double frame_scale = 1.0f;
    // private nint texture_ptr;

    private Dictionary<Vector2, Chunk> chunks = new Dictionary<Vector2, Chunk>();

    // public nint TexturePtr => texture_ptr;
    public double FrameScale => frame_scale;

    public Canvas(nint renderer, int width = 1400)
    {

    }

    public Vector2 WindowToCanvasPosition(Vector2 position_from_window)
    {
        float scale = (float)Math.Pow(Math.E, -1 * frame_scale);
        float canvas_x = (position_from_window.X - frame_position.X) / scale;
        float canvas_y = (position_from_window.Y - frame_position.Y) / scale;
        return new Vector2(canvas_x, canvas_y);
    }
    public Vector2 CanvasToWindowPosition(Vector2 position_from_canvas)
    {
        float scale = (float)Math.Pow(Math.E, -1 * frame_scale);
        float window_x = position_from_canvas.X * scale + frame_position.X;
        float window_y = position_from_canvas.Y * scale + frame_position.Y;
        return new Vector2(window_x, window_y);
    }

    public Vector2 WindowToChunkPosition(Vector2 position_from_window)
    {
        Vector2 canvas_pos = WindowToCanvasPosition(position_from_window);
        float chunk_x = (float)Math.Floor(canvas_pos.X / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;
        float chunk_y = (float)Math.Floor(canvas_pos.Y / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;
        return new Vector2(chunk_x, chunk_y);
    }


    public void FrameMove(float x, float y)
    {

        // Apply Motion 
        System.Console.WriteLine("frame move" + x + " " + y);
        frame_position += new Vector2((float)(Math.Pow(Math.E, -1 * frame_scale) * x), (float)(Math.Pow(Math.E, -1 * frame_scale) * y));
    }

    public void FrameZoom(int integerY)
    {
        double scale_factor = -((float)integerY * 0.2);
        System.Console.WriteLine(scale_factor);
        frame_scale += scale_factor;
    }

    public void Draw(nint renderer)
    {
        foreach (var chunk_key in chunks)
        {
            var chunk_position = chunk_key.Key;
            var chunk = chunk_key.Value;

            SDL.SetRenderTarget(renderer, nint.Zero);
            SDL.SetRenderDrawColor(renderer, 255, 255, 255, 255);
            SDL.RenderTexture(renderer, chunk.texture_ptr, 0, new SDL.FRect
            {
                X = this.CanvasToWindowPosition(chunk_position).X,
                Y = this.CanvasToWindowPosition(chunk_position).Y,
                W = (float)(Chunk.CHUNK_SIZE / frame_scale),
                H = (float)(Chunk.CHUNK_SIZE / frame_scale)
            });

        }
    }

    public void Paste(
        nint renderer,
        nint stroke_texture,
        Vector2 stroke_texture_position,
        Vector2 stroke_texture_dimensions)
    {
        //Check every chunk in the area stroke texture would be positioned in and put them on a queue,
        //initialize the chunks that do not exist

        for (int i = 0; i < stroke_texture_dimensions.Y; i += Chunk.CHUNK_SIZE)
        {
            for (int j = 0; j < stroke_texture_dimensions.X; j += Chunk.CHUNK_SIZE)
            {
                var x = stroke_texture_position.X + j;
                var y = stroke_texture_position.Y + i;

                var position = this.WindowToCanvasPosition(new Vector2(x, y));

                position.X %= (float)Math.Floor(position.X / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;
                position.Y %= (float)Math.Floor(position.Y / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;

                if (chunks.TryGetValue(position, out var _) == false)
                {
                    var new_chunk = new Chunk(renderer);
                    chunks[position] = new_chunk;
                }
                Chunk chunk = chunks[position];
                SDL.SetRenderTarget(renderer, chunk.texture_ptr);
                SDL.RenderTexture(renderer, stroke_texture, nint.Zero, new SDL.FRect
                {
                    X = position.X - stroke_texture_position.X + j,
                    Y = position.Y - stroke_texture_position.Y + i,
                    W = Chunk.CHUNK_SIZE * (float)frame_scale,
                    H = Chunk.CHUNK_SIZE * (float)frame_scale
                });
                SDL.SetRenderTarget(renderer, nint.Zero);
            }
        }
    }

    ~Canvas()
    {
        // SDL.DestroyTexture(texture_ptr);
    }

}
