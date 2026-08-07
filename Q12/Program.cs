using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a digit: ");
        int num=Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(num+" "+num+" "+num+" "+num); 
         Console.WriteLine($"{num}{num}{num}{num}"); 
             Console.WriteLine("{0}{1}{2}{3}",num,num,num,num); 
             Console.WriteLine("{0} {1} {2} {3}",num,num,num,num); 
    }
}