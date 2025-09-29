using System;

namespace ArrayPraticeMinMax;

class Program
{
    static void Main(string[] args)
    {
        int[] numbers = { 4, 6, 15, 63, 29, 1, 18, 78, 59, 43, 82 };
        int min = FindMin(numbers);
        int max = FindMax(numbers);
        Console.WriteLine($"Min: {min}, Max: {max}");
    }

    static int FindMin(int[] numbers)
    {
        int min = numbers[0];
        foreach (int i in numbers)
        {
            if (i < min)
            {
                min = i;
            }
        }
        return min;

    }
    static int FindMax(int[] numbers)
    {
        int max = numbers[0];
        foreach (int i in numbers)
        {
            if (i > max)
            {
                max = i;
            }
        }
        return max;
    }
}

