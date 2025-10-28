using System;

class Program
{
    static int Fibonacci(int n)
    {
        if (n == 1 || n == 2)  
            return 1;
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Choose a number for 'Fibonnacized': ");
        int num = int.Parse(Console.ReadLine());

        Console.WriteLine(Fibonacci(num));
    }
}
