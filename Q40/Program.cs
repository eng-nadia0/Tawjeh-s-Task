int[] numbers = { 5, 2, 5, 8, 10, 3 };

Console.Write("Input an integer: ");
int num = int.Parse(Console.ReadLine());

int count = 0;

foreach (int n in numbers)
{
    if (n == num)
        count++;
}

Console.WriteLine("Number of " + num + " present in the said array: " + count);