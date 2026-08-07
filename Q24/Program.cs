Console.Write("input a number(integer): ");
int num=Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Sum of the digits of the said integer: {0}",sum(num));

 static int sum(int n){
    int sum=0;
while (n > 0)
    {
        int s=n%10;
     sum+=s;  

     n/=10;
    }
return sum;
}