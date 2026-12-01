using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

var cal = new Calculator();
Console.WriteLine(cal.Sum(1, 2));
Console.WriteLine(cal.Sum(1.5, 2));
Console.WriteLine(cal.Sum(1, 2, 3));
cal.PrintResult(2.5, 4);
public class Calculator
{
    public int Sum(int a, int b) => a + b;
    public double Sum(double a, double b) => a + b;
    public int Sum(int a, int b, int c) => a + b + c;
    public void PrintResult(double a, double b)
    {
        Console.WriteLine($"{a}+{b}={Sum(a, b)}");
    }
    public (int dividend, int divider) Divide(int a, int b) => (a / b, a % b);
}

public class Person
{
    public string FullName { get; set; } = "";
}