Console.Write("ُُEnter the Scentence: ");

String Scentence =Console.ReadLine();
String[] words=Scentence.Split(' ',StringSplitOptions.None);
Console.WriteLine("the Main Scentence: "+ Scentence);
Console.Write("the Reversed Scentence: ");
for(int i = words.Length; i > 0; i--)
{
Console.Write(words[i-1]+" ");

    
}