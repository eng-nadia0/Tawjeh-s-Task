int Sprime=2;
int i=2;
int count=1;
while(count<=500){
    bool check=true;
for(int j = 2; j *j<=i ; j++)
{
   if(i%j==0){
   check =false;
   break;}
   
}
    if (check)
    {
        Sprime+=i;  
        count++;
    }
    i++;
}
Console.WriteLine(Sprime);

