using System.Reflection.Metadata;

int i = 1;
int ebob = 0;
int minNum = 0;
Console.Write("1.sayıyı giriniz: ");
int x = Convert.ToInt32(Console.ReadLine());
Console.Write("2. sayıyı giriniz: ");
int y = Convert.ToInt32(Console.ReadLine());

if (x > y)
{
    minNum = y;
    while (y >= i)
    {
        if (y % i == 0 && x % i == 0)
        {
            Console.WriteLine(i);
            ebob = i;
            i++;
        }
        else
        {
            i++;
        }
    }
    Console.Write("ebob" + ebob);
}
else
{
    minNum = x;
    while(x >= i)
    {
        if(x % i == 0 && y % i == 0)
        {
            Console.WriteLine(i);
            ebob = i;
            i++;
        }
        else
        {
            i++;
        }
    }
    Console.Write("ebob" + ebob);
}

