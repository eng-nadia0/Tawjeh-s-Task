Console.WriteLine("Enter sentence: ");
String sent=Console.ReadLine();
for(int i = 0; i < sent.Length; i++)
{
    if(sent.Substring(i,2).Equals("HP")){
   sent= sent.Remove(i,2);
   i--;
   }
}

Console.WriteLine(sent);