using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

Console.WriteLine(DayOfWeek.Tuesday);
Console.WriteLine((int)DayOfWeek.Tuesday);
DayOfWeek dayOfWeek = Enum.Parse<DayOfWeek>("Wednesday");
Console.WriteLine(dayOfWeek);
Console.WriteLine(Enum.IsDefined(dayOfWeek));
Console.WriteLine(Enum.TryParse<DayOfWeek>("Friday", out var other));
Console.WriteLine(Enum.IsDefined((DayOfWeek)9));
Console.WriteLine(Enum.IsDefined((DayOfWeek)2));
Console.WriteLine();

foreach(DayOfWeek d in Enum.GetValues(typeof(DayOfWeek)))
{
    Console.WriteLine($"{d} = {(int)d}");
}
Console.WriteLine(Describe(DayOfWeek.Thursday));
Console.WriteLine();

var auth = Authority.Read | Authority.Write;
Console.WriteLine(auth);
Console.WriteLine(auth.HasFlag(Authority.Write));
Console.WriteLine(auth.HasFlag(Authority.Delete));
auth |= Authority.Delete;
auth &= ~Authority.Write;
Console.WriteLine(auth);
static string Describe(DayOfWeek dayOfWeek) => dayOfWeek switch
{
    DayOfWeek.Monday or DayOfWeek.Tuesday => "Đầu tuần",
    DayOfWeek.Saturday or DayOfWeek.Sunday => "Cuối tuần",
    _ => "Giữa tuần"
};

enum DayOfWeek { Monday=2,Tuesday,Wednesday,Thursday,Saturday=7,Sunday}

[Flags]
enum Authority { None=0,Read=1,Write=2,Delete=4};