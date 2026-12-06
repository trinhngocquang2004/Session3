using System.Globalization;
using Lab3_13;
Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");
var ql = new QuanLyHocVien();
while (true)
{
    Console.WriteLine("
===== QUẢN LÝ HỌC VIÊN ===== ");
    Console.WriteLine("1. Thêm 2. Danh sách 3. Tìm theo mã 4. Thống kê 0. Thoát");
    Console.Write("Chọn: ");
    switch (Console.ReadLine())
    {
        case "1": ThemHocVien(); break;
        case "2": InDanhSach(); break;
        case "3": TimHocVien(); break;
        case "4": ThongKe(); break;
        case "0": return;
        default: Console.WriteLine("Lựa chọn không hợp lệ."); break;
    }
}
void ThemHocVien()
{
    Console.Write("Mã học viên: ");
    string ma = (Console.ReadLine() ?? "").Trim();
    if (ma.Length == 0)
    {
        Console.WriteLine("Mã không được rỗng.");
        return;
    }
    Console.Write("Họ tên: ");
    string hoTen = Console.ReadLine() ?? "";
    Console.Write("Điểm (0-10): ");
    double diem;
    while (!double.TryParse(Console.ReadLine(), out diem) || diem is < 0 or > 10)
        Console.Write("Điểm không hợp lệ, nhập lại: ");
    var hv = new HocVien { Ma = ma, HoTen = hoTen, Diem = diem };
    Console.WriteLine(ql.Them(hv) ? "Đã thêm học viên." : "Mã đã tồn tại.");
}
void InDanhSach()
{
    if (ql.SoLuong == 0)
    {
        Console.WriteLine("Danh sách trống.");
        return;
    }
    foreach (var hv in ql.DanhSach)
        Console.WriteLine(hv);
}
void TimHocVien()
{
    Console.Write("Nhập mã cần tìm: ");
    var hv = ql.TimTheoMa(Console.ReadLine() ?? "");
    Console.WriteLine(hv is null ? "Không tìm thấy." : hv);
}
void ThongKe()
{
    var (min, max, tb) = ql.ThongKe();
    Console.WriteLine($"Số học viên : {ql.SoLuong}");
    Console.WriteLine($"Điểm thấp nhất : {min:F1}");
    Console.WriteLine($"Điểm cao nhất : {max:F1}");
    Console.WriteLine($"Điểm trung bình : {tb:F2}");
    Console.WriteLine($"Số đối tượng HocVien đã tạo: {HocVien.SoDaTao} (kể cả bị trùng mã)");
}