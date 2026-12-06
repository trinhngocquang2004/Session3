using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

var acc = new Account { AccountNumber = "0123456789" };
acc.TopUp(1_000_000m);
bool ok1 = acc.Withdraw(300_000m);
bool ok2 = acc.Withdraw(2_000_000m);
bool ok3 = acc.Withdraw(-50_000m);

Console.WriteLine($"Rút 300.000 {ok1}, Rút 2.000.000 {ok2}, Rút -50.000 {ok3}");
Console.WriteLine($"Số dư: {acc.Balance:C0}");
public class Account
{
    public required string AccountNumber { get; init; }
    public decimal Balance { get;private set;  }
    public bool TopUp(decimal amount)
    {
        if(amount <= 0) return false;
        Balance += amount;
        Logging.Write($"Nạp vào {amount:C0}");
        return true;
    }

    public bool Withdraw(decimal amount)
    {
        if( amount <= 0||Balance<amount ) return false;
        Balance -= amount;
        Logging.Write($"Rút ra {amount:C0}");
        return true;
    }
}

file class Logging
{
    public static void Write(string message)=>Console.WriteLine($"[Log] {message}");
}