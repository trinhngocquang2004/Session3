Console.OutputEncoding = System.Text.Encoding.UTF8;
string duongDan = Path.Combine(Path.GetTempPath(), "lab3_log.txt");
// 1. khối using: Dispose được gọi ngay khi ra khỏi khối
using (var f = new GhiFile(duongDan))
{
    f.Ghi("Xin chào");
    f.Ghi("Lab 03");
}
Console.WriteLine("Đã đóng file. Nội dung:");
foreach (string dong in File.ReadLines(duongDan))
    Console.WriteLine($" {dong}");
// 2. gọi Dispose thủ công: gọi lần hai không gây hại
var h = new GhiFile(duongDan);
h.Dispose();
h.Dispose();
try
{
    h.Ghi("không thể ghi");
}
catch (ObjectDisposedException)
{
    Console.WriteLine("Không thể ghi sau khi Dispose");
}
// 3. using declaration: Dispose ở cuối phạm vi hiện tại
using var k = new GhiFile(duongDan);
k.Ghi("dòng cuối");
Console.WriteLine("Kết thúc chương trình");
public class GhiFile : IDisposable
{
    private readonly StreamWriter _w;
    private bool _disposed;
    public GhiFile(string duongDan) => _w = new StreamWriter(duongDan);
    public void Ghi(string s)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _w.WriteLine(s);
    }
    public void Dispose()
    {
        if (_disposed) return; // an toàn khi gọi nhiều lần
        _w.Dispose(); // giải phóng tài nguyên
        _disposed = true;
        Console.WriteLine(" [Dispose] đã giải phóng tài nguyên");
        GC.SuppressFinalize(this);
    }
}