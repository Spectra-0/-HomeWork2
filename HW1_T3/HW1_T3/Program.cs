using System;

class Program
{
    public void ProcessNumbers(int[] numbers)
    {
        if (numbers == null) return;
        if (numbers.Length == 0) return;

        foreach (var number in numbers)
        {
            if (number > 0)
                Console.WriteLine(number);
        }
    }
    static void Main()
    {
        int[] nums = {1, -2, 3, 0, 4};
        new Program().ProcessNumbers(nums);
    }
}