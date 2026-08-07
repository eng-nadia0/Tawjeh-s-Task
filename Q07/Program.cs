using System;

class Program
{
    static void Main()
    {
        Console.Write("First Number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        Console.Write("Second Number: ");
        int num2 = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
        Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
        Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
        Console.WriteLine($"{num1} / {num2} = {num1 / num2}");
        Console.WriteLine($"{num1} % {num2} = {num1 % num2}");
    }
}