Console.Write("Input first number: ");
double num1 = double.Parse(Console.ReadLine());

Console.Write("Input operation: ");
char operation = char.Parse(Console.ReadLine());

Console.Write("Input second number: ");
double num2 = double.Parse(Console.ReadLine());

double result = 0;

switch (operation)
{
    case '+':
        result = num1 + num2;
        break;

    case '-':
        result = num1 - num2;
        break;

    case '*':
    case 'x':
        result = num1 * num2;
        break;

    case '/':
        result = num1 / num2;
        break;

    default:
        Console.WriteLine("Invalid operation");
        return;
}

Console.WriteLine(num1 + " " + operation + " " + num2 + " = " + result);