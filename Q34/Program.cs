Console.Write("Input first integer: ");
int a = int.Parse(Console.ReadLine());

Console.Write("Input second integer: ");
int b = int.Parse(Console.ReadLine());

Console.Write("Input third integer: ");
int c = int.Parse(Console.ReadLine());

int largest = a;
int lowest = a;

if (b > largest)
    largest = b;

if (c > largest)
    largest = c;

if (b < lowest)
    lowest = b;

if (c < lowest)
    lowest = c;

Console.WriteLine("Largest of three: " + largest);
Console.WriteLine("Lowest of three: " + lowest);