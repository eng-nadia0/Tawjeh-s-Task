
using System;
using System.Collections.Generic;

public class Exercise15 {
       static void Main(string[] args)
    {
         
        Console.Write("Enter first num ");
         double w =Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter second num ");
         double m =Convert.ToDouble(Console.ReadLine());
         double abs=w-m;
         if(abs<0)abs*=-1;
        Console.WriteLine("Absolute Value: {0}",abs);
        if (w > m)
        {
        Console.WriteLine("Double Absolute Value: {0}",abs*2);
            
        }

    }
    }