using System;
using SDL3;

namespace DrawingProgram.UI;

public class FPSTicker : Label
{


    private ulong last_update_tick;

    private int frames_since_last_update;

    public FPSTicker(Context context) : base(context)
    {
        last_update_tick = SDL.GetTicks();
        frames_since_last_update = 0;
        SetText("FPS: 0");
        SetFontSize(20);

    }

    public override void Update()
    {
        base.Update();
        // SetFontSize(20);
        frames_since_last_update++;
        ulong current_tick = SDL.GetTicks();

        if (current_tick - last_update_tick >= 500)
        {
            var fps = frames_since_last_update * 1000.0 / (current_tick - last_update_tick);

            SetText($"FPS: {Math.Round(fps, 1)}");

            last_update_tick = current_tick;
            frames_since_last_update = 0;

        }

    }
}