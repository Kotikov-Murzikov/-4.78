
Console.Write("Введите первое число первой вертикали: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число первой вертикали: ");
double b = Convert.ToDouble(Console.ReadLine());

Console.Write("Введите первое число второй вертикали: ");
double c = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число второй вертикали: ");
double d = Convert.ToDouble(Console.ReadLine());

/*double t;
t = Math.Abs(c - e);
double c2;
c2 = Math.Abs(d - f);
double c22;
c22 = b + 1;
double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);*/

if (a == c & b == d)
{
    Console.WriteLine($"Поля одного цвета.");
}
else
{
    Console.WriteLine($"!НЕПРАВИЛЬНО!");
}