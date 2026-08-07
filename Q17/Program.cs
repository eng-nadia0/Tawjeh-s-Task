using System;
using System.Collections.Generic;

public class Exercise15 {
       static void Main(string[] args)
    {
         
        Console.Write("Enter first num ");
         int w =Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter second num ");

         int m =Convert.ToInt32(Console.ReadLine());

   
             
        Console.Write(check(w,m)); 
        


    }
    public static bool check(int n,int m)
    {
        return ((n<0&&m>0)||(m<0&&n>0))?true:false;
    }
}