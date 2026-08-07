Console.Write("Input a string (contains at least one 'w' char): ");
string str = Console.ReadLine();

int count = 0;

for (int i = 0; i < str.Length; i++)
{
    if (str[i] == 'w')
        count++;
}

if (count >= 1 && count <= 3)
    Console.WriteLine("True");
else
    Console.WriteLine("False");
