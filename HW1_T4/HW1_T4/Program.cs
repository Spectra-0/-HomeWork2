using System;

class Program
{
    public void PrintPositiveNumbers(int[] numbers)
    {
        foreach (var number in numbers)
        {
            if (number > 0)
                Console.WriteLine(number);
        }
    }

    static void Main()
    {
        int[] nums = { 5, -1, 3, 0, -2, 4};
        new Program().PrintPositiveNumbers(nums);
    }
}