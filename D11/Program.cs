Console.Write("Enter Number: ");
int input = Convert.ToInt32(Console.ReadLine());



    string binary = "";

    while (input > 0)
    {
        int remainder = input % 2;
        binary = remainder + binary;
        input = input / 2;
    }

    Console.WriteLine("Binary: " + binary);

