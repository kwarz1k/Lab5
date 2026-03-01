//Задание 2

//1
//try
//{
//    Console.WriteLine("Введите значение a: ");
//    double a = double.Parse(Console.ReadLine()!);
//    Console.WriteLine("Введите значение b: ");
//    double b = double.Parse(Console.ReadLine()!);
//    double x = -b / a;
//    Console.WriteLine($"x={x}:F2");
//}
//catch { }

//2
//try
//{
//    Console.WriteLine("Введите значение a: ");
//    double a = double.Parse(Console.ReadLine()!);
//    Console.WriteLine("Введите значение b: ");
//    double b = double.Parse(Console.ReadLine()!);
//    if (a == 0) throw new Exception("При a = 0 уравнение не является линейным");
//    double x = -b / a;
//    Console.WriteLine($"x={x:F2}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//3
//try
//{
//    Console.WriteLine("Введите значение a: ");
//    double a = double.Parse(Console.ReadLine()!);
//    Console.WriteLine("Введите значение b: ");
//    double b = double.Parse(Console.ReadLine()!);
//    if (a == 0) throw new Exception("Деление на ноль невозможно (a = 0)");
//    double x = -b / a;
//    Console.WriteLine($"x={x:F2}");
//}
//catch (FormatException ex)
//{
//    Console.WriteLine(ex.Message);
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//4
try
{
    Console.WriteLine("Введите значение a: ");
    double a = double.Parse(Console.ReadLine()!);
    Console.WriteLine("Введите значение b: ");
    double b = double.Parse(Console.ReadLine()!);
    if (a == 0) throw new LinearException("Коэффициент a не должен быть равен 0",new Linear(a,b));
    double x = -b / a;
    Console.WriteLine($"x={x:F2}");
}
catch (LinearException ex)
{
    Console.WriteLine(ex.Message + $"(a={ex.A}, b={ex.B})");
}
class Linear
{ 
    public double A { get; set; }
    public double B { get; set; }
    public Linear(double a, double b)
    {
        A = a;
        B = b;
    }
    public override string? ToString()
    {
        return $"({A};{B})";
    }
}
class LineartException : Exception
{
    public Linear Value { get; }
    public LinearException(string? message, Linear val) : base(message)
    {
        Value = val;
    }
}