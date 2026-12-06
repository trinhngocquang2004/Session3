using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

var cal = new Calculator();
Console.WriteLine(cal.Sum(1, 2));
Console.WriteLine(cal.Sum(1.5, 2));
Console.WriteLine(cal.Sum(1, 2, 3));
cal.PrintResult(2.5, 4);

//return tulple and split tulple
var (dividend, divisor) = cal.Divide(17, 5);
Console.WriteLine($"17 chia 5 được {dividend} dư {divisor}");
var result = cal.Divide(20,6);
Console.WriteLine($"20 chia 6 được{result.dividend} dư {result.divisor}");//using tulple's parameter

Person? person = null;
Console.WriteLine($"[{person?.FullName}]");
person?.FullName = "An";
Console.WriteLine($"[{person?.FullName}]");//error person still null

person = new Person();
person?.FullName = "An";
Console.WriteLine($"[{person.FullName}]");
public class Calculator
{
    public int Sum(int a, int b) => a + b;
    public double Sum(double a, double b) => a + b;
    public int Sum(int a, int b, int c) => a + b + c;
    public void PrintResult(double a, double b)
    {
        Console.WriteLine($"{a}+{b}={Sum(a, b)}");
    }
    public (int dividend, int divisor) Divide(int a, int b) => (a / b, a % b);
}

public class Person
{
    public string FullName { get; set; } = "";
}