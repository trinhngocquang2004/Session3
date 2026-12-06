using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

_ = new CountStudent("An");
_ = new CountStudent("Bình");
Console.WriteLine($"Number of students have been count:{CountStudent.Count}");
CountStudent.PrintCount();

Console.WriteLine("Before using Config");
Console.WriteLine(Config.AppName);
Console.WriteLine($"Started:{Config.StartAt<=DateTime.Now}");
public class CountStudent
{
    public static int Count { get; private set; }
    public string Name { get;}
    public CountStudent(string name)
    {
        Name = name;
        Count++;
    }
    public static void PrintCount() => Console.WriteLine($"Print count: {Count}");
}
public static class Config
{
    public static readonly string AppName;
    public static readonly DateTime StartAt;
    static Config()
    {
        Console.WriteLine("Static constructor has run");
        AppName = "Manage Students";
        StartAt= DateTime.Now;
    }
}