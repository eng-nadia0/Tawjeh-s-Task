using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter x: ");
        int x = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter y: ");
        int y = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter z: ");
        int z = Convert.ToInt32(Console.ReadLine());

        int result1 = (x + y) * z;
        int result2 = (x * y) + (y * z);

        Console.WriteLine($"(x + y) * z = {result1}");
        Console.WriteLine($"x * y + y * z = {result2}");
    }
}