using System;

class Program
{
    static void Main()
    {
        Console.Write("First Number: ");
        int first = Convert.ToInt32(Console.ReadLine());

        Console.Write("Second Number: ");
        int second = Convert.ToInt32(Console.ReadLine());

        int temp = first;
        first = second;
        second = temp;

        Console.WriteLine("After Swapping:");
        Console.WriteLine($"First Number = {first}");
        Console.WriteLine($"Second Number = {second}");
    }
}