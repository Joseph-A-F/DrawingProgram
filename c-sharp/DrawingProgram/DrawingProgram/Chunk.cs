using System.ComponentModel;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using SDL3;

namespace DrawingProgram;

public class Chunk
{
    public nint texture_ptr;
    public const int CHUNK_SIZE = 800;

    const SDL.PixelFormat rGBA8888 = SDL.PixelFormat.RGBA8888;
    public Chunk(nint renderer)
    {
        texture_ptr = SDL.CreateTexture(renderer,
                                        rGBA8888,
                                        SDL.TextureAccess.Target,
                                        CHUNK_SIZE,
                                        CHUNK_SIZE);
        if (texture_ptr == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to create SDL texture: {SDL.GetError()}");
        }

        SDL.SetRenderTarget(renderer, texture_ptr);
        SDL.SetRenderDrawColor(renderer, 0, 0, 0, 0);
        SDL.RenderClear(renderer);
        SDL.SetRenderTarget(renderer, nint.Zero);
    }

    // New static method to load a chunk from a PNG file
    public static Chunk Load(nint renderer, string path)
    {
        if (renderer == nint.Zero)
        {
            throw new InvalidOperationException("Renderer is not initialized");
        }
        if (string.IsNullOrEmpty(path))
        {
            throw new ArgumentException("Path cannot be null or empty");
        }
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"File not found: {path}");
        }
        Console.WriteLine($"Loading chunk texture from file: {path}");

        // nint texture = nint.Zero;
        // nint pPath;
        nint surface = SDL3.Image.Load(path);

        if (surface == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to load surface: {SDL.GetError()}");
        }

        // 2. Convert the Surface into a Texture (VRAM)
        nint texture = SDL.CreateTextureFromSurface(renderer, surface);

        // 3. Clean up the surface immediately
        SDL.DestroySurface(surface);

        if (texture == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to create texture: {SDL.GetError()}");
        }

        Console.WriteLine($"Loaded chunk texture to VRAM: {path}");
        // We need the texture to be a Target for drawing, but IMG_LoadTexture usually returns a Static texture.
        // So we create a new target texture and copy the loaded one onto it.
        Chunk chunk = new Chunk(renderer);

        SDL.SetRenderTarget(renderer, chunk.texture_ptr);
        SDL.SetTextureBlendMode(texture, SDL.BlendMode.None);
        SDL.RenderTexture(renderer, texture, nint.Zero, nint.Zero);
        SDL.SetRenderTarget(renderer, nint.Zero);

        SDL.DestroyTexture(texture);
        return chunk;
    }

    public void Save(nint renderer, string path)
    {
        nint old_target = SDL.GetRenderTarget(renderer);
        SDL.SetRenderTarget(renderer, texture_ptr);

        // SDL_RenderReadPixels in SDL3 returns an SDL_Surface pointer
        nint surface = SDL.RenderReadPixels(renderer, new SDL.Rect
        {
            X = 0,
            Y = 0,
            W = CHUNK_SIZE,
            H = CHUNK_SIZE
        });
        if (surface == nint.Zero)
        {
            SDL.SetRenderTarget(renderer, old_target);
            throw new InvalidOperationException($"Failed to read pixels from chunk: {SDL.GetError()}");
        }

        if (!SDL3.Image.SavePNG(surface, path))
        {
            SDL.DestroySurface(surface);
            SDL.SetRenderTarget(renderer, old_target);
            throw new InvalidOperationException($"Failed to save chunk to PNG: {SDL.GetError()}");
        }

        SDL.DestroySurface(surface);
        SDL.SetRenderTarget(renderer, old_target);
    }

    public void PasteTexture(nint renderer,
                               nint stroke_texture,
                               float scale,
                               Vector2 canvas_min,
                               float cx,
                               float cy,
                               Vector2 stroke_texture_position,
                               Vector2 stroke_texture_dimensions,
                               bool erase = false)
    {
        SDL.SetRenderTarget(renderer, texture_ptr);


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

    public SDL.Surface GetSurface(nint renderer)
    {
        var old_render_target = SDL.GetRenderTarget(renderer);
        SDL.SetRenderTarget(renderer, texture_ptr);
        nint surface_ptr = SDL.RenderReadPixels(renderer, new SDL.Rect
        {
            X = 0,
            Y = 0,
            W = CHUNK_SIZE,
            H = CHUNK_SIZE
        });
        if (surface_ptr == nint.Zero)
        {
            System.Console.WriteLine("Failed to read pixels from chunk: " + SDL.GetError());
            throw new InvalidOperationException("Failed to read pixels from chunk: " + SDL.GetError());
        }
        SDL.Surface surface = Marshal.PtrToStructure<SDL.Surface>(surface_ptr);

        SDL.SetRenderTarget(renderer, old_render_target);
        return surface;

    }

    public void Replace(nint renderer, nint texture_ptr)
    {
        var new_texture = SDL.CreateTexture(renderer, rGBA8888, SDL.TextureAccess.Target, CHUNK_SIZE, CHUNK_SIZE);
        var old_target = SDL.GetRenderTarget(renderer);
        SDL.SetRenderTarget(renderer, new_texture);
        SDL.RenderTexture(renderer, texture_ptr, nint.Zero, nint.Zero);
        if (this.texture_ptr != nint.Zero)
        {
            SDL.DestroyTexture(this.texture_ptr);
        }
        this.texture_ptr = new_texture;
        SDL.SetRenderTarget(renderer, old_target);
    }

    ~Chunk()
    {
        if (texture_ptr != nint.Zero)
        {
            SDL.DestroyTexture(texture_ptr);
        }
    }

}
