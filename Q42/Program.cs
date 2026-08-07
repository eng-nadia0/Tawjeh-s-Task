int[] array1 = { 1, 2, 2, 3, 3, 4, 5, 6, 5, 7, 7, 7, 8, 8, 1 };

int sum = 0;

for (int i = 0; i < array1.Length; i++)
{
    sum += array1[i];
}

Console.WriteLine("Sum: " + sum);