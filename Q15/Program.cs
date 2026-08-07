using System;
using System.Collections.Generic;

public class Exercise15 {
       static void Main(string[] args)
    {
        
         Console.Write("Enter the word ");
         string word =Console.ReadLine();
       
         Console.WriteLine(swapping(word));

             }
          public static string  swapping(string word)
    {
        return word.Length >1? word.Substring(word.Length-1)+word.Substring(1,word.Length-2)+word.Substring(0,1):word;
    }
    }
