using System;
using System.Collections.Generic;

public class Exercise15 {
       static void Main(string[] args)
    {
        
         Console.Write("Enter word and the index");
         string word =Console.ReadLine();
        int ind=Convert.ToInt32(Console.ReadLine());
         Console.WriteLine(remove(word,ind));

             }
          public static string  remove(string word,int n)
    {
        return word.Remove(n,1);
    }
    }

    
