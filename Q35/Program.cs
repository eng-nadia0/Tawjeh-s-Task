Console.Write("Input first integer: ");
int a = int.Parse(Console.ReadLine());

Console.Write("Input second integer: ");
int b = int.Parse(Console.ReadLine());

int distanceA = Math.Abs(20 - a);
int distanceB = Math.Abs(20 - b);

if (a == b)
    Console.WriteLine(0);
else if (distanceA < distanceB)
    Console.WriteLine(a);
else
    Console.WriteLine(b);