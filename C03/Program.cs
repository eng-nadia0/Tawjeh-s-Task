Console.Write("Input a number: ");
int num = int.Parse(Console.ReadLine());

if (num > 0)
{
    Console.WriteLine(num + " is a positive number");
}
else if (num < 0)
{
    Console.WriteLine(num + " is a negative number");
}
else
{
    Console.WriteLine("The number is zero");
}