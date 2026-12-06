using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

Console.WriteLine("new Student():");
var stu1 = new Student();
Console.WriteLine($"new Student(\"HV01\", \"Nguyễn An\"):");
var stu2 = new Student("HV01", "Nguyễn An");
Console.WriteLine(stu2);
var stu3 = new Student("HV02", "Trần Bình", 8.5);
Console.WriteLine(stu3);

var course = new Course("CNTT", "Công nghệ thông tin");
Console.WriteLine($"{course.Id}: {course.Name}");

var subject = new Subject { Name = "Lập trình C#" };
Console.WriteLine(subject.Name );

var (name, age) = ("An", 20);
Console.WriteLine($"{name}, {age} tuổi");
(int x, int y) = (1, 2);
(x, y) = (y, x);
Console.WriteLine($"x={x}, y={y}");
public class Student
{
    public string Id { get; }
    public string Name { get; set; }
    public double Mark { get; set; }
    public Student() : this("HV00", "Chưa đặt tên")
    {
        Console.WriteLine("    [Default constructor]");
    }
    public Student(string id, string name) : this(id, name, 0)
    {
        Console.WriteLine("    [Constructor with two parameters]");
    }
    public Student(string id, string name, double mark)
    {
        (Id, Name, Mark) = (id, name, mark);
        Console.WriteLine("    [Constructor with three parameters]");
    }
    public override string ToString()
    {
        return $"{Id} - {Name} - {Mark:F1}";
    }
}

public class Course(string id, string name)
{
    public string Id { get; } = id;
    public string Name = name;
}
public class Subject
{
    public required string Name { get; init; }
}