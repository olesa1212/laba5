Console.WriteLine("введите число a");
int a = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("введите число b");
int b = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("введите число c");
int c = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("введите число d");
int d = Convert.ToInt32(Console.ReadLine());
int s = 0;
if (a<=b&& b<=c && c <= d)
{
    for(int i=c; i>=c && i<=d; i++)
    {
        if (i % 2 != 0)
        {
            s += i;
        }
    }
    Console.WriteLine(s);
}
else
{
    Console.WriteLine("Нарушение условия задачи");
}
