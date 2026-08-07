using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter Number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        for (int i = 0; i <= 10; i++)
        {
            Console.WriteLine($"{number} * {i} = {number * i}");
        }
    }
}