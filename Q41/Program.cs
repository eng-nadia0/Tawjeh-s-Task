
int[] numbers = { 10, 20, 30, 40, 50 };

Console.Write("Input an integer: ");
int num = int.Parse(Console.ReadLine());

if (num == numbers[0] || num == numbers[numbers.Length - 1])
    Console.WriteLine("True");
else
    Console.WriteLine("False");