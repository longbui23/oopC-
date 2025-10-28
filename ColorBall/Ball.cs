using System;
public class Ball
{
    private int size;
    private Color color;
    private int throwCount;

    // Properties
    public int Size
    {
        get => size;
        set => size = value >= 0 ? value : 0; 
    }

    public Color Color
    {
        get => color;
        set => color = value;
    }

    // Constructor
    public Ball(int size, Color color)
    {
        Size = size;
        Color = color;
        throwCount = 0;
    }

    // Methods
    public void Pop()
    {
        Size = 0;
    }

    public void Throw()
    {
        if (Size > 0)
            throwCount++;
    }

    public int GetThrowCount()
    {
        return throwCount;
    }
}