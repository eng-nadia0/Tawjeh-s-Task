using System;

class Program
{
    static void Main()
    {
        Console.Write("First Number: ");
        int n1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Second Number: ");
        int n2 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Third Number: ");
        int n3 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Fourth Number: ");
        int n4 = Convert.ToInt32(Console.ReadLine());

        int average = (n1 + n2 + n3 + n4) / 4;

        Console.WriteLine($"Average = {average}");
    }
}