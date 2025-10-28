using System;

public class Color
{
    private int red;
    private int green;
    private int blue;
    private int alpha;

    // Properties
    public int Red
    {
        get => red;
        set => red = Clamp(value);
    }

    public int Green
    {
        get => green;
        set => green = Clamp(value);
    }

    public int Blue
    {
        get => blue;
        set => blue = Clamp(value);
    }

    public int Alpha
    {
        get => alpha;
        set => alpha = Clamp(value);
    }

    private int Clamp(int value) => Math.Max(0, Math.Min(255, value));

    // Constructor
    public Color(int r, int g, int b, int a)
    {
        Red = r;
        Green = g;
        Blue = b;
        Alpha = a;
    }

    public Color(int r, int g, int b) : this(r, g, b, 255) { }

    public int GetGrayscale()
        {
            return (Red + Green + Blue) / 3;
        }
}