Console.OutputEncoding = System.Text.Encoding.UTF8;

// class: kiểu tham chiếu – gán là sao chép địa chỉ
var c1 = new DiemLop { X = 1 };
var c2 = c1;
c2.X = 99;
Console.WriteLine($"class : c1.X = {c1.X}");

// struct: kiểu giá trị – gán là sao chép toàn bộ dữ liệu
var s1 = new DiemCau { X = 1 };
var s2 = s1;
s2.X = 99;
Console.WriteLine($"struct: s1.X = {s1.X}");

// so sánh bằng
Console.WriteLine($"class == (cùng đối tượng) : {c1 == c2}");
var c3 = new DiemLop { X = 1 };
var c4 = new DiemLop { X = 1 };
Console.WriteLine($"class == (hai đối tượng) : {c3 == c4}");
var s3 = new DiemCau { X = 1 };
var s4 = new DiemCau { X = 1 };
Console.WriteLine($"struct Equals : {s3.Equals(s4)}");
var r1 = new DiemRec(1);
var r2 = new DiemRec(1);
Console.WriteLine($"record == : {r1 == r2}");

// struct có giá trị mặc định, không bao giờ null
DiemCau macDinh = default;
Console.WriteLine($"default(struct).X = {macDinh.X}");

public class DiemLop { public int X { get; set; } }
public struct DiemCau { public int X { get; set; } }
public record DiemRec(int X);
