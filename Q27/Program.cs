int[] arr1=new int[5];
int[] arr2=new int[5];
Console.WriteLine("Enter First Array");
for(int i = 0; i < 5; i++)
{
arr1[i] = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("\nEnter Second Array");
for(int i = 0; i < 5; i++)
{
    arr2[i]=Convert.ToInt32(Console.ReadLine());
     arr1[i]*=arr2[i];
}

for(int i = 0; i < 5; i++)
{
    Console.Write(arr1[i]+" ");
}