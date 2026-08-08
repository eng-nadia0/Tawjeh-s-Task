Console.Write("Radius: ");
double radius = double.Parse(Console.ReadLine());

double surface = 4 * Math.PI * radius * radius;
double volume = (4.0 / 3.0) * Math.PI * radius * radius * radius;

Console.WriteLine(surface);
Console.WriteLine(volume);