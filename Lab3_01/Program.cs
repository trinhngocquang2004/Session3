using System.Globalization;

Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;
CultureInfo.CurrentCulture = new CultureInfo("vi-VN");

var product = new Product {Id="Sản phẩm", Name="Chuột không dây", Price=250_000m };
Console.WriteLine($"Id: {product.Id}");
Console.WriteLine($"Name; [{product.Name}]");
Console.WriteLine($"Price: {product.Price:C0}");
Console.WriteLine($"Has price: {product.HasPrice}");
Console.WriteLine($"CreatedAt: {product.CreatedAt:dd/MM/yyyy}");

product.IncreaseQuantity(5);
product.IncreaseQuantity(-3);
Console.WriteLine($"Quantity: {product.Quantity}");
product.Name = "   Bàn phím cơ   ";
Console.WriteLine($"New name: [{product.Name}]");
public class Product {
    public required string Id { get; init; }
    public string Name { get; set => field = value.Trim(); } = "";
    public decimal Price { get; set; }
    public int Quantity {  get; private set; }
    public DateTime CreatedAt { get; } = new DateTime(2026, 11, 18);
    public bool HasPrice => Price > 0;
    public void IncreaseQuantity(int n)
    {
        if (n > 0) Quantity += n;
    }
}