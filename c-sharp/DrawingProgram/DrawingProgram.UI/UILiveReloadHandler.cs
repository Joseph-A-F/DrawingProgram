using System;
using SDL3;


[assembly: System.Reflection.Metadata.MetadataUpdateHandler(typeof(DrawingProgram.UI.UILiveReloadHandler))]
namespace DrawingProgram.UI;

public static class UILiveReloadHandler
{
    public static void UpdateApplication(Type[] types)
    {
        System.Console.WriteLine("Live reload just occured...");
        // System.Console.WriteLine("Live reload just occured...");
        SDL.Event reload_event = new SDL.Event();
        reload_event.Type = (uint)SDL.EventType.User;
        reload_event.User.Code = 444;
        SDL.PushEvent(ref reload_event);
    }
}