Console.Write("Input a string: ");
string str = Console.ReadLine();

string word="";
for(int i = 0; i < str.Length; i++)
{
    if(i%2==1)
    word+=str[i];
}
Console.Write(word);