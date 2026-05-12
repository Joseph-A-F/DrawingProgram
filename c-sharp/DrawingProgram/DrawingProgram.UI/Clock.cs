using System;

namespace DrawingProgram.UI;

public class Clock : Label
{
    public Clock(Context context) : base(context)
    {
        DateTime now = DateTime.Now;
        SetFontSize(25);
        SetText(now.ToString("F"));
    }
}