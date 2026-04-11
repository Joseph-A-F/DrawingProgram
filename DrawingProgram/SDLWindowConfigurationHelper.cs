using SDL3;


namespace DrawingProgram;

/**
- TODO Functional Drawing onto a canvas surface 
- TODO Functional Drawing with pressure sensitivity
*/


public static class SDLWindowConfigurationHelper
{
    private const string WINDOW_CONFIGURATION_PATH = "window_configuration.txt";

    public static void LoadWindowConfiguration(out nint window, out nint renderer)
    {
        int window_width = 800;
        int window_height = 600;

        //Initializing SDL 
        if (!SDL.Init(SDL.InitFlags.Video))
        {
            SDL.LogError(SDL.LogCategory.System, "SDL could not initialize! SDL_Error: {0}");
        }

        //Creating Window
        if (!SDL.CreateWindowAndRenderer("DrawingProgram", window_width, window_height, 0, out var sdl_window, out var sdl_renderer))
        {
            SDL.LogError(SDL.LogCategory.System, "Window and renderer cannot be generated");
        }

        window = sdl_window;
        renderer = sdl_renderer;
        //checking to see if path exits.
        if (Path.Exists(WINDOW_CONFIGURATION_PATH))
        {
            string window_data_string = File.ReadAllText(WINDOW_CONFIGURATION_PATH);
            string[] values_str = window_data_string.Split("_");

            int[] ints = new int[values_str.Length];
            foreach (string value in values_str)
            {
                if (value != null && value.Length > 0)
                {
                    int element = int.Parse(value);
                    ints[Array.IndexOf(values_str,value)] = element;
                }
            }
            SDL.SetWindowPosition(window, ints[0], ints[1]);
            SDL.SetWindowSize(window, ints[2], ints[3]);
        }

        SDL.SetWindowResizable(window, true);
    }
    public static void SaveWindowConfiguration(nint window)
    {
        SDL.GetWindowPosition(window, out int x, out int y);
        SDL.GetWindowSize(window, out int width, out int height);

        int[] window_data = { x, y, width, height };
        string window_data_string = "";

        foreach (var data in window_data)
        {
            window_data_string += data.ToString() + "_";
        }
        System.Console.WriteLine(window_data_string);
        File.WriteAllText(WINDOW_CONFIGURATION_PATH, window_data_string);
    }

}
