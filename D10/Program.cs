Console.Write("Input first number: ");
int num1 = int.Parse(Console.ReadLine());

Console.Write("Input second number: ");
int num2 = int.Parse(Console.ReadLine());

if ((num1 % 2 == 0 && num2 % 2 == 0) ||
    (num1 % 2 != 0 && num2 % 2 != 0))
{
    Console.WriteLine("True");
}
else
{
    Console.WriteLine("False");
}