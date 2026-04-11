using SDL3;

namespace DrawingProgram;

class Chunk
{
    public nint texture_ptr;
    public const int CHUNK_SIZE = 800;

    public Chunk(nint renderer)
    {
        texture_ptr = SDL.CreateTexture(renderer,
                                        SDL.PixelFormat.RGBA8888,
                                        SDL.TextureAccess.Target,
                                        CHUNK_SIZE,
                                        CHUNK_SIZE);


        if (texture_ptr == nint.Zero)
        {
            throw new InvalidOperationException($"Failed to create SDL texture: {SDL.GetError()}");
        }


        System.Console.WriteLine("Filling Chunk..");
        SDL.SetRenderTarget(renderer, texture_ptr);
        SDL.SetRenderDrawColor(renderer, 0, 0, 0, 0);
        SDL.RenderClear(renderer);
        SDL.SetRenderTarget(renderer, nint.Zero);
    }


    ~Chunk()
    {
        SDL.DestroyTexture(texture_ptr);
    }

}
