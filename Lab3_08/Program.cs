using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

// 1. record class
var a = new HocVien("HV01", "An", 8.5);
var b = a with { Diem = 9.0 }; // sao chép + sửa, a không đổi
Console.WriteLine(a); // ToString tự sinh
Console.WriteLine(b);
Console.WriteLine($"a == b ? {a == b}"); // so sánh theo giá trị
var banSao = new HocVien("HV01", "An", 8.5);
Console.WriteLine($"a == bản sao giống hệt ? {a == banSao}");
var (ma, ten, diem) = a; // deconstruct tự sinh
Console.WriteLine($"{ma} | {ten} | {diem}");

// 2. record struct: kiểu giá trị, thuộc tính sửa được
var d1 = new Diem(1, 2);
d1.X = 5;
var d1Mau = new Diem(5, 2);
Console.WriteLine($"d1 == Diem(5, 2) ? {d1 == d1Mau}");

// 3. readonly record struct: bất biến hoàn toàn
var d2 = new DiemBatBien(1, 2);
// d2.X = 5; // LỖI biên dịch
Console.WriteLine(d2);

// 4. bất biến nông: record chứa List vẫn thêm phần tử được
var lop = new Lop("CNTT1", ["An"]);
lop.HocViens.Add("Bình");
Console.WriteLine($"Lớp {lop.Ten} có {lop.HocViens.Count} học viên");

public record HocVien(string Ma, string Ten, double Diem);
public record struct Diem(int X, int Y);
public readonly record struct DiemBatBien(int X, int Y);
public record Lop(string Ten, List<string> HocViens);
