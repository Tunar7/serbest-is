using System.Text.Json;
using CourierDelivery.Models;

namespace CourierDelivery.Data;

/// <summary>Məlumatları yaddaşda saxlayır və data.json faylına yazır (verilənlər bazası lazım deyil).</summary>
public static class DataStore
{
    public static List<Customer> Customers = new();
    public static List<Courier> Couriers = new();
    public static List<Order> Orders = new();

    private static readonly string FilePath = Path.Combine(AppContext.BaseDirectory, "data.json");

    private class Db
    {
        public List<Customer> Customers { get; set; } = new();
        public List<Courier> Couriers { get; set; } = new();
        public List<Order> Orders { get; set; } = new();
    }

    public static int NextId(IEnumerable<int> ids) => ids.Any() ? ids.Max() + 1 : 1;

    public static void Load()
    {
        if (!File.Exists(FilePath))
        {
            Seed();
            Save();
            return;
        }
        try
        {
            var db = JsonSerializer.Deserialize<Db>(File.ReadAllText(FilePath)) ?? new Db();
            Customers = db.Customers;
            Couriers = db.Couriers;
            Orders = db.Orders;
        }
        catch
        {
            MessageBox.Show("data.json oxunmadı, boş məlumatla başlanır.", "Xəta");
        }
    }

    public static void Save()
    {
        var db = new Db { Customers = Customers, Couriers = Couriers, Orders = Orders };
        var json = JsonSerializer.Serialize(db, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(FilePath, json);
    }

    private static void Seed()
    {
        Customers.Add(new Customer { Id = 1, FullName = "Əli Məmmədov", Phone = "050 111 22 33", Address = "Bakı, Nizami küç. 10" });
        Customers.Add(new Customer { Id = 2, FullName = "Leyla Həsənova", Phone = "055 444 55 66", Address = "Bakı, Xətai pr. 25" });
        Couriers.Add(new Courier { Id = 1, FullName = "Rəşad Əliyev", Phone = "070 777 88 99", Vehicle = "Motosiklet" });
        Couriers.Add(new Courier { Id = 2, FullName = "Elvin Quliyev", Phone = "051 222 33 44", Vehicle = "Velosiped" });
        Orders.Add(new Order
        {
            Id = 1, CustomerId = 1, CourierId = 1, Description = "Sənəd bağlaması",
            FromAddress = "Bakı, 28 May", ToAddress = "Bakı, Nizami küç. 10",
            Price = 5, Status = OrderStatus.Assigned
        });
    }
}
