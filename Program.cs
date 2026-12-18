using System.Globalization;
using System.Text;

class Program
{
    const double Tolerance = 1e-9;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        double a = ReadSide("a");
        double b = ReadSide("b");
        double c = ReadSide("c");

        if (!AreAllPositive(a, b, c))
        {
            Console.WriteLine("Помилка: усі сторони повинні бути додатними числами.");
            return;
        }

        if (!CanFormTriangle(a, b, c))
        {
            Console.WriteLine("Помилка: трикутник з такими сторонами не існує.");
            return;
        }

        PrintTriangleInfo(a, b, c);
    }

    static double ReadSide(string name)
    {
        while (true)
        {
            Console.Write($"Введіть сторону {name}: ");
            string input = Console.ReadLine() ?? "";

            if (TryParseNumber(input, out double side))
            {
                return side;
            }

            Console.WriteLine("Це не число, спробуйте ще раз.");
        }
    }

    static bool TryParseNumber(string input, out double number)
    {
        string normalized = input.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
    }

    static bool AreAllPositive(double a, double b, double c)
    {
        return a > 0 && b > 0 && c > 0;
    }

    static bool CanFormTriangle(double a, double b, double c)
    {
        return a + b > c && a + c > b && b + c > a;
    }

    static double GetPerimeter(double a, double b, double c)
    {
        return a + b + c;
    }

    static double GetArea(double a, double b, double c)
    {
        double p = GetPerimeter(a, b, c) / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    static bool AreEqual(double x, double y)
    {
        return Math.Abs(x - y) < Tolerance;
    }

    static bool IsEquilateral(double a, double b, double c)
    {
        return AreEqual(a, b) && AreEqual(b, c);
    }

    static bool IsIsosceles(double a, double b, double c)
    {
        return AreEqual(a, b) || AreEqual(b, c) || AreEqual(a, c);
    }

    static bool IsRight(double a, double b, double c)
    {
        return AreEqual(a * a + b * b, c * c)
            || AreEqual(a * a + c * c, b * b)
            || AreEqual(b * b + c * c, a * a);
    }

    static string GetTriangleType(double a, double b, double c)
    {
        if (IsEquilateral(a, b, c))
        {
            return "рівносторонній";
        }

        if (IsIsosceles(a, b, c))
        {
            return "рівнобедрений";
        }

        if (IsRight(a, b, c))
        {
            return "прямокутний";
        }

        return "довільний";
    }

    static void PrintTriangleInfo(double a, double b, double c)
    {
        Console.WriteLine();
        Console.WriteLine($"Периметр: {GetPerimeter(a, b, c):F2}");
        Console.WriteLine($"Площа: {GetArea(a, b, c):F2}");
        Console.WriteLine($"Вид трикутника: {GetTriangleType(a, b, c)}");
    }
}
