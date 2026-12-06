Console.OutputEncoding = System.Text.Encoding.UTF8;
// 1. implicit: Met -> int (không mất thông tin)
Met m = new(25);
int n = m;
Console.WriteLine(n + 5);
// 2. explicit: int -> Met (có thể ném ngoại lệ nên phải ép kiểu)
Met m2 = (Met)40;
Console.WriteLine(m2);
try
{
    Met loi = (Met)(-3);
}
catch (ArgumentOutOfRangeException e)
{
    Console.WriteLine($"Lỗi tại tham số {e.ParamName}");
}
// 3. checked / unchecked khi ép kiểu số
int lon = 300;
byte b1 = unchecked((byte)lon);
Console.WriteLine(b1);
try
{
    byte b2 = checked((byte)lon);
}
catch (OverflowException)
{
    Console.WriteLine("Tràn số");
}
// 4. record struct + implicit từ decimal
Tien t = 1500m;
Tien t2 = 1500m;
Console.WriteLine(t);
Console.WriteLine(t == t2);
// 5. toán tử + cho Met
Console.WriteLine(m + m2);
public readonly struct Met
{
    public int GiaTri { get; }
    public Met(int giaTri) => GiaTri = giaTri;
    public static implicit operator int(Met m) => m.GiaTri;
    public static explicit operator Met(int v) =>
        v < 0 ? throw new ArgumentOutOfRangeException(nameof(v), "Độ dài không âm") :
        new Met(v);
    public static Met operator +(Met a, Met b) => new(a.GiaTri + b.GiaTri);
    public override string ToString() => $"{GiaTri} m";
}
public readonly record struct Tien(decimal GiaTri)
{
    public static implicit operator Tien(decimal v) => new(v);
}