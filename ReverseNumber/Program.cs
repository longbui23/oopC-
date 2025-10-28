using System;

class Program
{
    static void Main(string[] args)
    {
        GenerateNumbers gen = new GenerateNumbers();
        int[] numbers = gen.GenerateNumbersArray();
        gen.PrintNumbers(numbers);
        gen.Reverse(numbers);
        gen.PrintNumbers(numbers);
    }
}
