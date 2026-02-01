using System;

class Program
{
    public int Divide(int a, int b)
    {
        if (b == 0)
            return 0;

        return a / b;
    }

    static void Main()
    {
        var prog = new Program();
        Console.WriteLine(prog.Divide(10, 2));
        Console.WriteLine(prog.Divide(10, 0));
    }
}