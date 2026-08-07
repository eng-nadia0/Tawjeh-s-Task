
using System;
using System.Collections.Generic;

public class Exercise15 {
       static void Main(string[] args)
    {
         
        Console.Write("Enter The num ");
         int w =Convert.ToInt32(Console.ReadLine());

       
       if(Math.Abs(w-200)<=20||Math.Abs(w-100)<=20)
       Console.WriteLine(true);
       else
       Console.WriteLine(false);


    }
    }