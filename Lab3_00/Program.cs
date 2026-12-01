using System.Globalization;
using Lab3_00;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

Student student1 = new Student();
var student2 = new Student();
Student student3 = new();

var student4 = new Student() { Id = "Student01", FullName = "Nguyễn An", Mark = 8.5 };

student1.Id = "Student00";
student1.FullName = "Chưa đặt tên";
Console.WriteLine(student1);
Console.WriteLine(student4);
Console.WriteLine($"Xếp loại của {student4.FullName}: {student4.Evaluate()}");

var student5= student4;
student5.FullName = "Trần Bình";
Console.WriteLine($"student4.FullName = {student4.FullName}");
Console.WriteLine($"student2 ==student3 ? {student2 == student3}");

try
{
    student4.Mark = 11;
}
catch(ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Lỗi: Tham số {e.ParamName} không hợp lệ");
}

Student? studentNull = null;
Console.WriteLine($"[{studentNull?.FullName}]");    