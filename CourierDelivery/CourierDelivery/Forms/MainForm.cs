using CourierDelivery.Data;
using CourierDelivery.Models;

namespace CourierDelivery.Forms;

public class MainForm : Form
{
    private readonly DataGridView gridOrders = MakeGrid();
    private readonly DataGridView gridCouriers = MakeGrid();
    private readonly DataGridView gridCustomers = MakeGrid();
    private readonly TextBox txtSearch = new() { Width = 200, Margin = new Padding(5, 9, 5, 5) };
    private readonly Label lblStats = new()
    {
        Dock = DockStyle.Bottom, Height = 32, TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(8, 0, 0, 0), BackColor = Color.WhiteSmoke
    };

    public MainForm()
    {
        Text = "Kuryer və Çatdırılma Xidməti";
        ClientSize = new Size(1100, 620);
        StartPosition = FormStartPosition.CenterScreen;

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(BuildOrdersTab());
        tabs.TabPages.Add(BuildCouriersTab());
        tabs.TabPages.Add(BuildCustomersTab());
        Controls.Add(tabs);
        Controls.Add(lblStats);

        txtSearch.TextChanged += (s, e) => RefreshOrders();
        RefreshAll();
    }

    // ---------- UI köməkçiləri ----------
    private static DataGridView MakeGrid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
        BackgroundColor = Color.White
    };

    private static FlowLayoutPanel Toolbar() => new() { Dock = DockStyle.Top, Height = 48 };

    private static Button Btn(string text, Action action)
    {
        var b = new Button { Text = text, AutoSize = true, Height = 30, Margin = new Padding(5, 7, 0, 5) };
        b.Click += (s, e) => action();
        return b;
    }

    private static void Info(string msg) =>
        MessageBox.Show(msg, "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);

    private static bool Confirm(string msg) =>
        MessageBox.Show(msg, "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private static int SelectedId(DataGridView g) =>
        g.CurrentRow == null ? 0 : (int)g.CurrentRow.Cells["Id"].Value;

    // ---------- Tablar ----------
    private TabPage BuildOrdersTab()
    {
        var page = new TabPage("Sifarişlər");
        var bar = Toolbar();
        bar.Controls.Add(Btn("Yeni sifariş", AddOrder));
        bar.Controls.Add(Btn("Redaktə", EditOrder));
        bar.Controls.Add(Btn("Sil", DeleteOrder));
        bar.Controls.Add(Btn("Yolda", () => SetStatus(OrderStatus.OnTheWay)));
        bar.Controls.Add(Btn("Çatdırıldı", () => SetStatus(OrderStatus.Delivered)));
        bar.Controls.Add(Btn("Ləğv et", () => SetStatus(OrderStatus.Cancelled)));
        bar.Controls.Add(new Label { Text = "Axtar:", AutoSize = true, Margin = new Padding(25, 13, 0, 0) });
        bar.Controls.Add(txtSearch);
        page.Controls.Add(gridOrders);
        page.Controls.Add(bar);
        return page;
    }

    private TabPage BuildCouriersTab()
    {
        var page = new TabPage("Kuryerlər");
        var bar = Toolbar();
        bar.Controls.Add(Btn("Əlavə et", AddCourier));
        bar.Controls.Add(Btn("Redaktə", EditCourier));
        bar.Controls.Add(Btn("Sil", DeleteCourier));
        page.Controls.Add(gridCouriers);
        page.Controls.Add(bar);
        return page;
    }

    private TabPage BuildCustomersTab()
    {
        var page = new TabPage("Müştərilər");
        var bar = Toolbar();
        bar.Controls.Add(Btn("Əlavə et", AddCustomer));
        bar.Controls.Add(Btn("Redaktə", EditCustomer));
        bar.Controls.Add(Btn("Sil", DeleteCustomer));
        page.Controls.Add(gridCustomers);
        page.Controls.Add(bar);
        return page;
    }

    // ---------- Yeniləmə ----------
    private void RefreshAll()
    {
        RefreshOrders();
        RefreshCouriers();
        RefreshCustomers();
        RefreshStats();
    }

    private void RefreshOrders()
    {
        string q = txtSearch.Text.Trim().ToLower();
        var rows = DataStore.Orders.Select(o =>
        {
            var c = DataStore.Customers.FirstOrDefault(x => x.Id == o.CustomerId);
            var k = DataStore.Couriers.FirstOrDefault(x => x.Id == o.CourierId);
            return new
            {
                Id = o.Id,
                Müştəri = c?.FullName ?? "-",
                Kuryer = k?.FullName ?? "-",
                Təsvir = o.Description,
                Haradan = o.FromAddress,
                Hara = o.ToAddress,
                Qiymət = o.Price.ToString("0.00"),
                Status = o.Status.Az(),
                Tarix = o.CreatedAt.ToString("dd.MM.yyyy HH:mm")
            };
        })
        .Where(r => q == "" ||
                    r.Müştəri.ToLower().Contains(q) || r.Kuryer.ToLower().Contains(q) ||
                    r.Təsvir.ToLower().Contains(q) || r.Status.ToLower().Contains(q))
        .ToList();
        gridOrders.DataSource = rows;
    }

    private void RefreshCouriers()
    {
        gridCouriers.DataSource = DataStore.Couriers.Select(k => new
        {
            Id = k.Id,
            Ad = k.FullName,
            Telefon = k.Phone,
            Nəqliyyat = k.Vehicle,
            AktivSifariş = DataStore.Orders.Count(o => o.CourierId == k.Id &&
                (o.Status == OrderStatus.Assigned || o.Status == OrderStatus.OnTheWay))
        }).ToList();
    }

    private void RefreshCustomers()
    {
        gridCustomers.DataSource = DataStore.Customers.Select(c => new
        {
            Id = c.Id,
            Ad = c.FullName,
            Telefon = c.Phone,
            Ünvan = c.Address,
            SifarişSayı = DataStore.Orders.Count(o => o.CustomerId == c.Id)
        }).ToList();
    }

    private void RefreshStats()
    {
        var o = DataStore.Orders;
        int active = o.Count(x => x.Status is OrderStatus.New or OrderStatus.Assigned or OrderStatus.OnTheWay);
        int delivered = o.Count(x => x.Status == OrderStatus.Delivered);
        int cancelled = o.Count(x => x.Status == OrderStatus.Cancelled);
        decimal income = o.Where(x => x.Status == OrderStatus.Delivered).Sum(x => x.Price);
        lblStats.Text = $"Cəmi: {o.Count}   |   Aktiv: {active}   |   Çatdırılıb: {delivered}   |   Ləğv: {cancelled}   |   Gəlir: {income:0.00} AZN";
    }

    private void Commit()
    {
        DataStore.Save();
        RefreshAll();
    }

    // ---------- Sifarişlər ----------
    private Order SelectedOrder()
    {
        var o = DataStore.Orders.FirstOrDefault(x => x.Id == SelectedId(gridOrders));
        if (o == null) Info("Əvvəlcə siyahıdan sifariş seçin.");
        return o;
    }

    private void AddOrder()
    {
        if (DataStore.Customers.Count == 0) { Info("Əvvəlcə müştəri əlavə edin."); return; }
        var o = new Order { Id = DataStore.NextId(DataStore.Orders.Select(x => x.Id)), CreatedAt = DateTime.Now };
        using var f = new OrderForm(o);
        if (f.ShowDialog(this) == DialogResult.OK)
        {
            DataStore.Orders.Add(o);
            Commit();
        }
    }

    private void EditOrder()
    {
        var o = SelectedOrder();
        if (o == null) return;
        using var f = new OrderForm(o);
        if (f.ShowDialog(this) == DialogResult.OK) Commit();
    }

    private void DeleteOrder()
    {
        var o = SelectedOrder();
        if (o == null) return;
        if (Confirm("Sifariş silinsin?"))
        {
            DataStore.Orders.Remove(o);
            Commit();
        }
    }

    private void SetStatus(OrderStatus status)
    {
        var o = SelectedOrder();
        if (o == null) return;
        if (status != OrderStatus.Cancelled && o.CourierId == 0)
        {
            Info("Əvvəlcə sifarişə kuryer təyin edin (Redaktə düyməsi).");
            return;
        }
        o.Status = status;
        Commit();
    }

    // ---------- Kuryerlər ----------
    private static readonly string[] CourierLabels = { "Ad Soyad", "Telefon", "Nəqliyyat" };

    private void AddCourier()
    {
        using var f = new FieldsForm("Yeni kuryer", CourierLabels);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        var v = f.Values;
        DataStore.Couriers.Add(new Courier
        {
            Id = DataStore.NextId(DataStore.Couriers.Select(x => x.Id)),
            FullName = v[0], Phone = v[1], Vehicle = v[2]
        });
        Commit();
    }

    private void EditCourier()
    {
        var k = DataStore.Couriers.FirstOrDefault(x => x.Id == SelectedId(gridCouriers));
        if (k == null) { Info("Siyahıdan kuryer seçin."); return; }
        using var f = new FieldsForm("Kuryeri redaktə et", CourierLabels, new[] { k.FullName, k.Phone, k.Vehicle });
        if (f.ShowDialog(this) != DialogResult.OK) return;
        var v = f.Values;
        k.FullName = v[0]; k.Phone = v[1]; k.Vehicle = v[2];
        Commit();
    }

    private void DeleteCourier()
    {
        var k = DataStore.Couriers.FirstOrDefault(x => x.Id == SelectedId(gridCouriers));
        if (k == null) { Info("Siyahıdan kuryer seçin."); return; }
        if (DataStore.Orders.Any(o => o.CourierId == k.Id &&
            (o.Status == OrderStatus.Assigned || o.Status == OrderStatus.OnTheWay)))
        {
            Info("Bu kuryerin aktiv sifarişi var, silmək olmaz.");
            return;
        }
        if (!Confirm("Kuryer silinsin?")) return;
        foreach (var o in DataStore.Orders.Where(o => o.CourierId == k.Id)) o.CourierId = 0;
        DataStore.Couriers.Remove(k);
        Commit();
    }

    // ---------- Müştərilər ----------
    private static readonly string[] CustomerLabels = { "Ad Soyad", "Telefon", "Ünvan" };

    private void AddCustomer()
    {
        using var f = new FieldsForm("Yeni müştəri", CustomerLabels);
        if (f.ShowDialog(this) != DialogResult.OK) return;
        var v = f.Values;
        DataStore.Customers.Add(new Customer
        {
            Id = DataStore.NextId(DataStore.Customers.Select(x => x.Id)),
            FullName = v[0], Phone = v[1], Address = v[2]
        });
        Commit();
    }

    private void EditCustomer()
    {
        var c = DataStore.Customers.FirstOrDefault(x => x.Id == SelectedId(gridCustomers));
        if (c == null) { Info("Siyahıdan müştəri seçin."); return; }
        using var f = new FieldsForm("Müştərini redaktə et", CustomerLabels, new[] { c.FullName, c.Phone, c.Address });
        if (f.ShowDialog(this) != DialogResult.OK) return;
        var v = f.Values;
        c.FullName = v[0]; c.Phone = v[1]; c.Address = v[2];
        Commit();
    }

    private void DeleteCustomer()
    {
        var c = DataStore.Customers.FirstOrDefault(x => x.Id == SelectedId(gridCustomers));
        if (c == null) { Info("Siyahıdan müştəri seçin."); return; }
        if (DataStore.Orders.Any(o => o.CustomerId == c.Id))
        {
            Info("Bu müştərinin sifarişləri var, silmək olmaz.");
            return;
        }
        if (!Confirm("Müştəri silinsin?")) return;
        DataStore.Customers.Remove(c);
        Commit();
    }
}
