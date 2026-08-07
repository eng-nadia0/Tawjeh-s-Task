
int[] array1 = new int[5];

Console.WriteLine("Enter elements of first array:");

for (int i = 0; i < 5; i++)
{
    array1[i] = int.Parse(Console.ReadLine());
}



int[] array2 = new int[5];

Console.WriteLine("Enter elements of second array:");

for (int i = 0; i < 5; i++)
{
    array2[i] = int.Parse(Console.ReadLine());
}


if (array1[0] == array2[0] ||
    array1[array1.Length - 1] == array2[array2.Length - 1])
{
    Console.WriteLine("True");
}
else
{
    Console.WriteLine("False");
}