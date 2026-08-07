Console.WriteLine("Entert the sentence: ");
String sentence=Console.ReadLine();

int size=sentence.Length;
if(size<4){
Console.WriteLine(sentence);
return;
}
String last=sentence.Substring(size-4,4);
 int n=4;  
while (n>0)
{
    Console.Write(last);
 n--;
}
