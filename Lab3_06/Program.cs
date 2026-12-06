using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

int a = 5;
Double(a);
Console.WriteLine($"param: a={a}");
DoubleRef(ref a);
Console.WriteLine($"ref: a={a}");
Console.WriteLine();

DivideWithRemainder(17,5,out int q, out int r);
Console.WriteLine($"17/5={q} with a remainder of {r}");
DivideWithRemainder(17, 5,out int _, out int re);
Console.WriteLine($"17/5 has a remainder of {re}");
Console.WriteLine();

Console.WriteLine(Length(new Mark(3, 4)));
Console.WriteLine();

var student = new Student { Name = "An" };
Rename(student);
Console.WriteLine(student.Name);
Reset(student);
Console.WriteLine(student.Name);
ResetRef(ref student);
Console.WriteLine(student.Name);
Console.WriteLine();

Console.WriteLine(Sum(1, 2, 3, 4));
Console.WriteLine(Sum());
Console.WriteLine(SumSpan(5, 6, 7));
Welcome("An");
Welcome(message: "Chào mừng", name: "Bình");

static void Double(int value) => value *= 2;
static void DoubleRef(ref int value) => value *= 2;
static void DivideWithRemainder(int dividend, int divisor,out int quotient,out int remainder)
{
    quotient=dividend/divisor; 
    remainder=divisor%divisor;
}
static double Length(in Mark p) => Math.Sqrt(p.X * p.X + p.Y * p.Y);
static void Rename(Student student) => student.Name = "Bình";
static void Reset(Student student) => student = new Student { Name = "Chi" };
static void ResetRef(ref Student student) => student = new Student { Name = "Chi" };
static int Sum(params int[] array) => array.Sum();
static int SumSpan(params ReadOnlySpan<int> array)
{
    int t = 0;
    foreach (var number in array) t += number;
    return t;
}
static void Welcome(string name, string message = "Xin chào") => Console.WriteLine($"{message} {name}!");

class Student { public string Name { get; set; } = "";  }
readonly record struct Mark(double X, double Y);