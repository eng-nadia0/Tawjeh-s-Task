
Console.WriteLine("Enter sentence: ");
String sent=Console.ReadLine();
bool check=false;
for(int i = 0; i < sent.Length-1; i++)
{
    if(sent.Substring(i,2).Equals("PH")){
    check=true;
    break;
   }
}
if(check)
 Console.WriteLine("PH");
else 
 Console.WriteLine(sent);
