Console.OutputEncoding = System.Text.Encoding.UTF8;

var a = new PhanSo(1, 2);
var b = new PhanSo(1, 3);
Console.WriteLine($"{a} + {b} = {a + b}");
Console.WriteLine($"{a} - {b} = {a - b}");
Console.WriteLine($"{a} * {b} = {a * b}");
Console.WriteLine($"{a} / {b} = {a / b}");
Console.WriteLine($"2/4 == 1/2 ? {new PhanSo(2, 4) == a}"); // tự rút gọn nên bằng nhau
Console.WriteLine($"a == b ? {a == b}");
Console.WriteLine(new PhanSo(1, -2)); // dấu chuyển lên tử số
Console.WriteLine(new PhanSo(2, 4) + new PhanSo(2, 4)); // 1/1 hiển thị là 1
try
{
    _ = new PhanSo(1, 0);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Lỗi: tham số {ex.ParamName}");
}

public readonly record struct PhanSo
{
    public int Tu { get; }
    public int Mau { get; }

    public PhanSo(int tu, int mau)
    {
        if (mau == 0)
            throw new ArgumentException("Mẫu số phải khác 0", nameof(mau));
        int g = UocChungLonNhat(Math.Abs(tu), Math.Abs(mau));
        if (mau < 0) { tu = -tu; mau = -mau; }
        Tu = tu / g;
        Mau = mau / g;
    }

    // toán tử phải là public static
    public static PhanSo operator +(PhanSo x, PhanSo y) => new(x.Tu * y.Mau + y.Tu * x.Mau, x.Mau * y.Mau);
    public static PhanSo operator -(PhanSo x, PhanSo y) => new(x.Tu * y.Mau - y.Tu * x.Mau, x.Mau * y.Mau);
    public static PhanSo operator *(PhanSo x, PhanSo y) => new(x.Tu * y.Tu, x.Mau * y.Mau);
    public static PhanSo operator /(PhanSo x, PhanSo y) => new(x.Tu * y.Mau, x.Mau * y.Tu);

    public override string ToString() => Mau == 1 ? $"{Tu}" : $"{Tu}/{Mau}";

    private static int UocChungLonNhat(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        return a;
    }
}
