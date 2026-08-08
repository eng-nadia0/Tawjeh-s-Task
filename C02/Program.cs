Console.Write("Input a number: ");
int num = int.Parse(Console.ReadLine());

if (num % 2 == 0)
{
    Console.WriteLine(num + " is an even integer");
}
else
{
    Console.WriteLine(num + " is an odd integer");
}