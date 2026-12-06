namespace Lab3_13;

public enum HocLuc { Yeu, TrungBinh, Kha, Gioi }
public class HocVien
{
    private static int _soDaTao; // đếm số đối tượng đã tạo
    public static int SoDaTao => _soDaTao;
    public required string Ma { get; init; }
    public string HoTen
    {
        get;
        set => field = value.Trim(); // C# 14: tự cắt khoảng trắng
    } = "";
    public double Diem
    {
        get;
        set
        {
            if (value is < 0 or > 10)
                throw new ArgumentOutOfRangeException(nameof(value), "Điểm phải từ 0 đến 10");
            field = value;
        }
    }
    // thuộc tính tính toán dùng switch expression
    public HocLuc XepLoai => Diem switch
    {
        >= 8 => HocLuc.Gioi,
        >= 6.5 => HocLuc.Kha,
        >= 5 => HocLuc.TrungBinh,
        _ => HocLuc.Yeu
    };
    public HocVien() => _soDaTao++;
    public override string ToString()
    {
        string loai = XepLoai switch
        {
            HocLuc.Gioi => "Giỏi",
            HocLuc.Kha => "Khá",
            HocLuc.TrungBinh => "Trung bình",
            _ => "Yếu"
        };
        return $"{Ma,-6} {HoTen,-18} {Diem,5:F1} {loai}";
    }
}