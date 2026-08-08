Console.Write("Input a symbol: ");
char ch = char.Parse(Console.ReadLine());

if (char.IsDigit(ch))
{
    Console.WriteLine("It's a digit");
}
else if ("aeiou".Contains(ch))
{
    Console.WriteLine("It's a lowercase vowel");
}
else if ("AEIOU".Contains(ch))
{
    Console.WriteLine("It's an uppercase vowel");
}
else
{
    Console.WriteLine("It's any other symbol");
}