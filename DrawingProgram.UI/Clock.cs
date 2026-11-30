using System;
using SDL3;

namespace DrawingProgram.UI;

public class Clock : Label
{
    public Clock(Context context) : base(context)
    {
        SetFontSize(15);
        DateTime now = DateTime.Now;
        SetText(now.ToString("F"));
    }

    public override void Update()
    {

        base.Update();
        SDL.GetCurrentTime(out var ticks);
        // this.margin.SetRepulse(4);
        // this.margin.AddVelocity(0, (float)Math.Sin(ticks / 1000000000.00) * 3 - 6);
        DateTime now = DateTime.Now;
        SetText(now.ToString("F"));
        // System.Console.WriteLine(this.margin.shape_rect.ToString());

    }
}