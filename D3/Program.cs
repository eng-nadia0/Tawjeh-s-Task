String username="mohamedahmed";
String password="Mohamed123@";
int check=3;
while (check>0)
{
        Console.WriteLine("Enter username ");
    String user=Console.ReadLine();
        Console.WriteLine("Enter password");

    String pass=Console.ReadLine();
    if(user==username && pass == password)
    {
        Console.WriteLine("Right details");
        break;
    }
    else
    {
        Console.WriteLine("Try again");
        check--;
    }

}
if (check == 0)
{
        Console.WriteLine("Rejected");
    
}