namespace Lab3_13;

public class QuanLyHocVien
{
    private readonly List<HocVien> _ds = []; // List sẽ học kỹ ở Bài 6
    public int SoLuong => _ds.Count;
    public IReadOnlyList<HocVien> DanhSach => _ds;
    public bool Them(HocVien hv)
    {
        if (TimTheoMa(hv.Ma) is not null) return false; // không cho trùng mã
        _ds.Add(hv);
        return true;
    }
    public HocVien? TimTheoMa(string ma)
    {
        foreach (var hv in _ds)
        {
            if (hv.Ma.Equals(ma, StringComparison.OrdinalIgnoreCase))
                return hv;
        }
        return null;
    }
    // trả về nhiều giá trị bằng tuple
    public (double Min, double Max, double TrungBinh) ThongKe()
    {
        if (_ds.Count == 0) return (0, 0, 0);
        double min = double.MaxValue, max = double.MinValue, tong = 0;
        foreach (var hv in _ds)
        {
            min = Math.Min(min, hv.Diem);
            max = Math.Max(max, hv.Diem);
            tong += hv.Diem;
        }
        return (min, max, tong / _ds.Count);
    }
}