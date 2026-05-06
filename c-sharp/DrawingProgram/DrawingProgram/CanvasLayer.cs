using System.Numerics;
using System.Runtime.InteropServices;
using SDL3;

namespace DrawingProgram;

// Should make it white by default for now
class CanvasLayer
{
    private Vector2 frame_position = new Vector2(0, 0);
    private double frame_scale = 1.0f;

    private Dictionary<Vector2, Chunk> chunks = new Dictionary<Vector2, Chunk>();
    public string ProjectFolder { get; set; } = "default_project";
    public string LayerName { get; set; } = "layer1";
    public double FrameScale => frame_scale;
    private SDL.BlendMode eraser_blend_mode;
    private bool eraser_blend_mode_initialized = false;

    public CanvasLayer(nint renderer, int width = 1400)
    {

    }

    public Vector2 WindowToCanvasPosition(Vector2 position_from_window)
    {
        float scale = (float)CameraScale();
        float canvas_x = (position_from_window.X - frame_position.X) / scale;
        float canvas_y = (position_from_window.Y - frame_position.Y) / scale;
        return new Vector2(canvas_x, canvas_y);
    }

    private double CameraScale()
    {
        return Math.Pow(Math.E, -1 * frame_scale);
    }

    public Vector2 CanvasToWindowPosition(Vector2 position_from_canvas)
    {
        float scale = (float)CameraScale();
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
        float x1 = (float)(CameraScale() * x);
        float y1 = (float)(CameraScale() * y);
        frame_position += new Vector2(x1, y1);
    }

    public void Recenter()
    {
        frame_position = new Vector2(0, 0);
    }

    public void ResetZoom()
    {
        frame_scale = 1.0f;
    }

    public void FrameZoom(int integerY)
    {
        double scale_factor = -((float)integerY * 0.2);
        System.Console.WriteLine(scale_factor);
        frame_scale += scale_factor;
    }

    public void FrameZoom(int amount, Vector2 mousePos)
    {
        Vector2 canvasPos = WindowToCanvasPosition(mousePos);
        FrameZoom(amount);
        Vector2 newWindowPos = CanvasToWindowPosition(canvasPos);
        frame_position += (mousePos - newWindowPos);
    }

    private void InitializeEraserBlendMode()
    {
        if (eraser_blend_mode_initialized) return;

        eraser_blend_mode = SDL.ComposeCustomBlendMode(
            SDL.BlendFactor.Zero,
            SDL.BlendFactor.OneMinusSrcAlpha,
            SDL.BlendOperation.Add,
            SDL.BlendFactor.Zero,
            SDL.BlendFactor.OneMinusSrcAlpha,
            SDL.BlendOperation.Add
        );
        eraser_blend_mode_initialized = true;
    }

    public void PasteTexture(
        nint renderer,
        nint stroke_texture,
        Vector2 stroke_texture_position,
        Vector2 stroke_texture_dimensions,
        bool erase = false)
    {
        if (erase)
        {
            InitializeEraserBlendMode();
        }

        Vector2 win_min = stroke_texture_position;
        Vector2 win_max = stroke_texture_position + stroke_texture_dimensions;

        Vector2 canvas_min = WindowToCanvasPosition(win_min);
        Vector2 canvas_max = WindowToCanvasPosition(win_max);


        float min_chunk_x = (float)Math.Floor(canvas_min.X / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;
        float min_chunk_y = (float)Math.Floor(canvas_min.Y / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;
        float max_chunk_x = (float)Math.Floor(canvas_max.X / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;
        float max_chunk_y = (float)Math.Floor(canvas_max.Y / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;

        float scale = (float)Math.Pow(Math.E, -1 * frame_scale);

        for (float cx = min_chunk_x; cx <= max_chunk_x; cx += Chunk.CHUNK_SIZE)
        {
            for (float cy = min_chunk_y; cy <= max_chunk_y; cy += Chunk.CHUNK_SIZE)
            {
                var chunk_pos = new Vector2(cx, cy);

                if (!chunks.ContainsKey(chunk_pos))
                {
                    chunks[chunk_pos] = new Chunk(renderer);
                }
                Chunk chunk = chunks[chunk_pos];

                SDL.SetRenderTarget(renderer, chunk.texture_ptr);
                if (erase)
                {
                    SDL.SetTextureBlendMode(stroke_texture, eraser_blend_mode);
                }
                else
                {
                    SDL.SetTextureBlendMode(stroke_texture, SDL.BlendMode.Blend);
                }

                float dst_x = canvas_min.X - cx;
                float dst_y = canvas_min.Y - cy;
                float dst_w = stroke_texture_dimensions.X / scale;
                float dst_h = stroke_texture_dimensions.Y / scale;

                SDL.RenderTexture(renderer, stroke_texture, nint.Zero, new SDL.FRect
                {
                    X = dst_x,
                    Y = dst_y,
                    W = dst_w,
                    H = dst_h
                });

                SDL.SetRenderTarget(renderer, nint.Zero);
            }
        }
    }

    /**
    Renders a grid guide for per pixel drawing
    */
    public void RenderPixelGrid(nint renderer)
    {
        throw new NotImplementedException();
    }

    /**
    Renders a grid like overlay showing the chunk grid of chunks in gray, and initialized chunks outlined in black or white
    */
    public void RenderChunkGrid(nint renderer)
    {

        SDL.GetWindowSize(SDL.GetRenderWindow(renderer), out int w, out int h);
        float scale = (float)Math.Pow(Math.E, -1 * frame_scale);
        float scaled_chunk_size = Chunk.CHUNK_SIZE * scale;

        Vector2 topLeft = WindowToCanvasPosition(new Vector2(0, 0));
        Vector2 bottomRight = WindowToCanvasPosition(new Vector2(w, h));

        float startX = (float)Math.Floor(topLeft.X / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;
        float startY = (float)Math.Floor(topLeft.Y / Chunk.CHUNK_SIZE) * Chunk.CHUNK_SIZE;

        for (float x = startX; x <= bottomRight.X; x += Chunk.CHUNK_SIZE)
        {
            for (float y = startY; y <= bottomRight.Y; y += Chunk.CHUNK_SIZE)
            {
                Vector2 chunkPos = new Vector2(x, y);
                Vector2 winPos = CanvasToWindowPosition(chunkPos);

                SDL.FRect rect = new SDL.FRect
                {
                    X = winPos.X,
                    Y = winPos.Y,
                    W = scaled_chunk_size,
                    H = scaled_chunk_size
                };

                if (chunks.ContainsKey(chunkPos))
                {
                    SDL.SetRenderDrawColor(renderer, 0, 0, 0, 255);
                }
                else
                {
                    SDL.SetRenderDrawColor(renderer, 150, 150, 150, 100);
                }

                SDL.RenderRect(renderer, ref rect);
            }
        }

    }

    public void Render(nint renderer)
    {
        foreach (var chunk_key in chunks)
        {
            var chunk_position = chunk_key.Key;
            var chunk = chunk_key.Value;

            SDL.SetRenderTarget(renderer, nint.Zero);
            SDL.SetRenderDrawColor(renderer, 255, 255, 255, 255);
            float scale = (float)Math.Pow(Math.E, -1 * frame_scale);
            SDL.RenderTexture(renderer, chunk.texture_ptr, 0, new SDL.FRect
            {
                X = this.CanvasToWindowPosition(chunk_position).X,
                Y = this.CanvasToWindowPosition(chunk_position).Y,
                W = Chunk.CHUNK_SIZE * scale,
                H = Chunk.CHUNK_SIZE * scale
            });

        }
    }


    public void Save(nint renderer)
    {
        if (!Directory.Exists(ProjectFolder))
        {
            Directory.CreateDirectory(ProjectFolder);
        }

        string layerFolder = Path.Combine(ProjectFolder, LayerName);
        if (!Directory.Exists(layerFolder))
        {
            Directory.CreateDirectory(layerFolder);
        }

        LayerMeta meta = new LayerMeta { Name = LayerName };

        foreach (var entry in chunks)
        {
            Vector2 chunkPos = entry.Key;
            Chunk chunk = entry.Value;

            string fileName = $"chunk_{chunkPos.X}_{chunkPos.Y}.png";
            string filePath = Path.Combine(layerFolder, fileName);

            chunk.Save(renderer, filePath);
            Console.WriteLine($"Saving chunk: {filePath} -  {chunkPos.X} {chunkPos.Y}");
            meta.Chunks.Add(new ChunkMeta
            {
                X = chunkPos.X,
                Y = chunkPos.Y,
                FileName = fileName
            });
        }


        string metaPath = Path.Combine(layerFolder, "layer_meta.json");
        string json = System.Text.Json.JsonSerializer.Serialize(meta, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(metaPath, json);
    }

    public static CanvasLayer Load(nint renderer, string projectFolder, string layerName)
    {
        string layerFolder = Path.Combine(projectFolder, layerName);
        string metaPath = Path.Combine(layerFolder, "layer_meta.json");

        if (!File.Exists(metaPath))
        {
            throw new FileNotFoundException($"Layer metadata not found at {metaPath}");
        }

        string json = File.ReadAllText(metaPath);
        LayerMeta? meta = System.Text.Json.JsonSerializer.Deserialize<LayerMeta>(json);

        if (meta == null)
        {
            throw new InvalidOperationException($"Failed to deserialize layer metadata at {metaPath}");
        }

        CanvasLayer layer = new CanvasLayer(renderer);
        layer.ProjectFolder = projectFolder;
        layer.LayerName = layerName;

        foreach (var chunkMeta in meta.Chunks)
        {
            string chunkPath = Path.Combine(layerFolder, chunkMeta.FileName);
            Console.WriteLine($"Loading chunk: {chunkPath} - {chunkMeta.X} {chunkMeta.Y}");
            if (File.Exists(chunkPath))
            {
                Vector2 pos = new Vector2(chunkMeta.X, chunkMeta.Y);
                layer.chunks[pos] = Chunk.Load(renderer, chunkPath);
            }
        }

        return layer;
    }

    ~CanvasLayer()
    {
        // SDL.DestroyTexture(texture_ptr);
    }

}
