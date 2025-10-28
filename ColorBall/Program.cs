class Program
{
    static void Main(string[] args)
    {
        // Create some colors
        Color redColor = new Color(255, 0, 0);
        Color greenColor = new Color(0, 255, 0);
        Color blueColor = new Color(0, 0, 255, 128); 

        // Create balls
        Ball ball1 = new Ball(10, redColor);
        Ball ball2 = new Ball(5, greenColor);
        Ball ball3 = new Ball(8, blueColor);

        // Throw balls
        ball1.Throw();
        ball1.Throw();
        ball2.Throw();
        ball3.Throw();
        ball3.Throw();
        ball3.Throw();


        ball2.Pop();
        ball2.Throw();

        Console.WriteLine($"Ball 1 thrown {ball1.GetThrowCount()} times.");
        Console.WriteLine($"Ball 2 thrown {ball2.GetThrowCount()} times.");
        Console.WriteLine($"Ball 3 thrown {ball3.GetThrowCount()} times.");

        // Print grayscale
        Console.WriteLine($"Ball 1 color grayscale: {ball1.Color.GetGrayscale()}");
        Console.WriteLine($"Ball 2 color grayscale: {ball2.Color.GetGrayscale()}");
        Console.WriteLine($"Ball 3 color grayscale: {ball3.Color.GetGrayscale()}");
    }
}