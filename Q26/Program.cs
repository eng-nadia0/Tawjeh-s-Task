Console.WriteLine("Enter Hexadecimal number:");
//   4B0
//   arr={4,12,0};
     //   2  1 0


  String hexa=Console.ReadLine();

int[] arr = new int[hexa.Length];
  for(int i = 0; i < hexa.Length; i++)
{
    if(hexa[i] == 'A')
    arr[i]=10;
    else if(hexa[i] == 'B')
    arr[i]=11;
       else if(hexa[i] == 'C')
    arr[i]=12;
       else if(hexa[i] == 'D')
    arr[i]=13;
      else if(hexa[i] == 'E')
    arr[i]=14;
      else if(hexa[i] == 'F')
    arr[i]=15;
    else
    arr[i]=hexa[i]-'0';


}
int count=0;
int deci=0;
for(int i = arr.Length; i > 0; i--)
{
double re=Math.Pow(16, count);
    deci+=arr[i-1]*(int)re;
    count++;
}
Console.WriteLine(deci);