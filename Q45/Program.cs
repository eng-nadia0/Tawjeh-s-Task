int[] array = new int[3];

Console.WriteLine("Enter 3 integers:");

for (int i = 0; i < 3; i++)
{
    array[i] = int.Parse(Console.ReadLine());
}

int first = array[0];

array[0] = array[1];
array[1] = array[2];
array[2] = first;

Console.WriteLine("After rotating array becomes:");

for (int i = 0; i < 3; i++)
{
    Console.Write(array[i] + " ");
}