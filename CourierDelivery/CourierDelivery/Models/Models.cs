namespace CourierDelivery.Models;

public enum OrderStatus { New, Assigned, OnTheWay, Delivered, Cancelled }

public static class StatusExtensions
{
    public static string Az(this OrderStatus s) => s switch
    {
        OrderStatus.New       => "Yeni",
        OrderStatus.Assigned  => "Kuryer təyin edildi",
        OrderStatus.OnTheWay  => "Yolda",
        OrderStatus.Delivered => "Çatdırıldı",
        OrderStatus.Cancelled => "Ləğv edildi",
        _ => s.ToString()
    };
}

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
}

public class Courier
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Vehicle { get; set; } = "";
}

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int CourierId { get; set; }          // 0 = kuryer təyin edilməyib
    public string Description { get; set; } = "";
    public string FromAddress { get; set; } = "";
    public string ToAddress { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public OrderStatus Status { get; set; } = OrderStatus.New;
}
