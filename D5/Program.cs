Console.Write("Input the radius of the circle: ");
double radius = double.Parse(Console.ReadLine());

double perimeter = 2 * Math.PI * radius;
double area = Math.PI * radius * radius;

Console.WriteLine("Perimeter of Circle : " + perimeter);
Console.WriteLine("Area of Circle : " + area);