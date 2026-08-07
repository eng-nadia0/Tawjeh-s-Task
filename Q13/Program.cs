class Program
{
    static void Main()
    {

         Console.Write("Enter the amount of celsius: ");
        int celsius=Convert.ToInt32(Console.ReadLine());
    int Kilvin=celsius + 273;
    double fehrenhit=celsius * 18 / 10 + 32;
      Console.WriteLine("Kelvin = {0}", Kilvin);
      Console.WriteLine("fehrenhit = {0}", fehrenhit);

    }
    }