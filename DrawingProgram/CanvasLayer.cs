using System.Numerics;
using System.Runtime.InteropServices;
using SDL3;

namespace DrawingProgram;

//TODO: Make the project file and global canvas state and logic a seperate class that this class is a member of 
// DrawingProgram -> ProjectFile has CanvasLayer[] as a member
// DrawingProgram's projectfile would be named file
class CanvasLayer
{
    struct ChunkHistory
    {
        public SDL.Surface chunk_buffer;
        public Vector2 position;
    }
    public string ProjectFolder { get; set; } = "default_project";
    public string LayerName { get; set; } = "layer1";
    private Dictionary<Vector2, Chunk> chunks = new Dictionary<Vector2, Chunk>();
    private Stack<List<ChunkHistory>> chunk_history = new Stack<List<ChunkHistory>>();
    private Vector2 frame_position = new Vector2(0, 0);
    private double frame_scale = 1.0f;
    public double FrameScale => frame_scale;
    private SDL.BlendMode eraser_blend_mode;
    private bool eraser_blend_mode_initialized = false;
    private bool show_grid = false;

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
        System.Console.WriteLine("frame move" + x + " " + y);
        float x1 = (float)(CameraScale() * x);
        float y1 = (float)(CameraScale() * y);
        frame_position += new Vector2(x1, y1);
        show_grid = true;
    }

    public void Recenter()
    {
        frame_position = new Vector2(0, 0);
        show_grid = true;
    }

    public void ResetZoom()
    {
        frame_scale = 1.0f;
        show_grid = true;
    }

    public void FrameZoom(int integerY)
    {
        double scale_factor = -((float)integerY * 0.2);
        System.Console.WriteLine(scale_factor);
        frame_scale += scale_factor;
        show_grid = true;
    }

    public void FrameZoom(int amount, Vector2 mousePos)
    {
        Vector2 canvasPos = WindowToCanvasPosition(mousePos);
        FrameZoom(amount);
        Vector2 newWindowPos = CanvasToWindowPosition(canvasPos);
        frame_position += (mousePos - newWindowPos);
        show_grid = true;
    }

    //TODO: I don't like this here 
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

        List<ChunkHistory> old_chunks = new List<ChunkHistory>();


        for (float chunk_x = min_chunk_x; chunk_x <= max_chunk_x; chunk_x += Chunk.CHUNK_SIZE)
        {
            for (float chunk_y = min_chunk_y; chunk_y <= max_chunk_y; chunk_y += Chunk.CHUNK_SIZE)
            {
                var chunk_pos = new Vector2(chunk_x, chunk_y);

                if (!chunks.ContainsKey(chunk_pos))
                {
                    chunks[chunk_pos] = new Chunk(renderer);
                }
                if (erase)
                { 
                    SDL.SetTextureBlendMode(stroke_texture, eraser_blend_mode);
                }
                else
                {
                    SDL.SetTextureBlendMode(stroke_texture, SDL.BlendMode.Blend);
                }
                Chunk chunk = chunks[chunk_pos];
                old_chunks.Add(new ChunkHistory
                {
                    chunk_buffer = chunk.GetSurface(renderer),
                    position = chunk_pos
                });

                SDL.SetTextureScaleMode(stroke_texture, SDL.ScaleMode.Nearest);
                chunk.PasteTexture(renderer,
                                   stroke_texture,
                                   scale,
                                   canvas_min,
                                   chunk_x,
                                   chunk_y,
                                   stroke_texture_position,
                                   stroke_texture_dimensions,
                                   erase);


            }
        }
        chunk_history.Push(old_chunks);
    }

    /**
    Renders a grid guide for per pixel drawing
    */
    public void RenderPixelGrid(nint renderer)
    {
        throw new NotImplementedException();
    }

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
                    SDL.SetRenderDrawColor(renderer, 255 / 2 * 2 / 3, 255 / 2 * 2 / 3, 255 / 2 * 2 / 3, 50);
                }
                else
                {
                    SDL.SetRenderDrawColor(renderer, 255 / 2 * 7 / 8, 255 / 2 * 7 / 8, 255 / 2 * 7 / 8, 25);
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
            SDL.SetTextureScaleMode(chunk.texture_ptr, SDL.ScaleMode.Nearest);
            float scale = (float)Math.Pow(Math.E, -1 * frame_scale);
            SDL.RenderTexture(renderer, chunk.texture_ptr, 0, new SDL.FRect
            {
                X = this.CanvasToWindowPosition(chunk_position).X,
                Y = this.CanvasToWindowPosition(chunk_position).Y,
                W = Chunk.CHUNK_SIZE * scale,
                H = Chunk.CHUNK_SIZE * scale
            });

        }
        if (show_grid)
        {
            RenderChunkGrid(renderer);
            show_grid = false;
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

    public void Undo(nint renderer)
    {
        if (chunk_history.Count == 0) return;

        List<ChunkHistory> old_chunks = chunk_history.Pop();
        foreach (var old_chunk in old_chunks)
        {
            if (!chunks.ContainsKey(old_chunk.position))
            {
                chunks[old_chunk.position] = new Chunk(renderer);
            }
            nint old_chunk_ptr = SDL.CreateSurface(Chunk.CHUNK_SIZE, Chunk.CHUNK_SIZE, SDL.PixelFormat.RGBA8888);
            if (old_chunk_ptr == nint.Zero)
            {
                throw new InvalidOperationException($"Failed to create SDL surface: {SDL.GetError()}");
            }
            Marshal.StructureToPtr<SDL.Surface>(old_chunk.chunk_buffer, old_chunk_ptr, false);

            chunks[old_chunk.position].Replace(renderer, SDL.CreateTextureFromSurface(renderer, old_chunk_ptr));

            SDL.DestroySurface(old_chunk_ptr);
            // TODO FIX MEMORY LEAK
        }
    }

    ~CanvasLayer()
    {
        // SDL.DestroyTexture(texture_ptr);
    }

}
