using System;

class Program
{
    static void Main()
    {
        Console.Write("First Number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Second Number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Third Number: ");
        int num3 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"{num1} x {num2} x {num3} = {num1 * num2 * num3}");
    }
}