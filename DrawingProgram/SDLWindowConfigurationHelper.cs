using System.Text.Json;
using SDL3;

namespace DrawingProgram;

public class WindowConfig
{
    public int X { get; set; } = 800;
    public int Y { get; set; } = 600;
    public int Width { get; set; } = 800;
    public int Height { get; set; } = 600;
}

public static class SDLWindowConfigurationHelper
{
    private const string WINDOW_CONFIGURATION_PATH = "window_configuration.json";

    public static void LoadWindowConfiguration(out nint window, out nint renderer)
    {
        WindowConfig config = new WindowConfig();

        // Initializing SDL 
        if (!SDL.Init(SDL.InitFlags.Video))
        {
            SDL.LogError(SDL.LogCategory.System, "SDL could not initialize! SDL_Error: {0}");
        }
        SDL3.TTF.Init();
        if (File.Exists(WINDOW_CONFIGURATION_PATH))
        {
            try
            {
                string json = File.ReadAllText(WINDOW_CONFIGURATION_PATH);
                var loadedConfig = JsonSerializer.Deserialize<WindowConfig>(json);
                if (loadedConfig != null)
                {
                    config = loadedConfig;
                }
            }
            catch (Exception ex)
            {
                SDL.LogDebug(SDL.LogCategory.System, $"Failed to load window config: {ex.Message}");
            }
        }

        // Creating Window
        if (!SDL.CreateWindowAndRenderer("DrawingProgram", config.Width, config.Height, 0, out var sdl_window, out var sdl_renderer))
        {
            SDL.LogError(SDL.LogCategory.System, "Window and renderer cannot be generated");
        }

        window = sdl_window;
        renderer = sdl_renderer;

        SDL.SetWindowPosition(window, config.X, config.Y);
        SDL.SetWindowResizable(window, true);
    }

    public static void SaveWindowConfiguration(nint window)
    {
        SDL.GetWindowPosition(window, out int x, out int y);
        SDL.GetWindowSize(window, out int width, out int height);

        var config = new WindowConfig
        {
            X = x,
            Y = y,
            Width = width,
            Height = height
        };

        try
        {
            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(WINDOW_CONFIGURATION_PATH, json);
        }
        catch (Exception ex)
        {
            SDL.LogDebug(SDL.LogCategory.System, $"Failed to save window config: {ex.Message}");
        }
    }
}
