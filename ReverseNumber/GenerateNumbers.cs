using System;

public class GenerateNumbers
{
    public int[] GenerateNumbersArray(int length = 10)
    {
        int[] numbers = new int[length];
        for (int i = 0; i < length; i++)
        {
            numbers[i] = i + 1;
        }
        return numbers;
    }

    public void Reverse(int[] numbers)
    {
        int l = 0;
        int r = numbers.Length - 1;

        while (l < r)
        {
            int temp = numbers[l];
            numbers[l] = numbers[r];
            numbers[r] = temp;

            l++;
            r--;
        }
    }

    public void PrintNumbers(int[] numbers)
    {
        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine();
    }
}
