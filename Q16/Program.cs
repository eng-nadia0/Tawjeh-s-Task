using System;
using System.Collections.Generic;

public class Exercise15 {
       static void Main(string[] args)
    {
         
        Console.Write("Enter the word ");
         string word =Console.ReadLine();

        
            Console.WriteLine(word.Substring(0,1)+word+word.Substring(0,1));
    }
}