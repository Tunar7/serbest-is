using CourierDelivery.Data;
using CourierDelivery.Models;

namespace CourierDelivery.Forms;

public class OrderForm : Form
{
    private readonly Order order;
    private readonly ComboBox cbCustomer = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cbCourier = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox cbStatus = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtDesc = new();
    private readonly TextBox txtFrom = new();
    private readonly TextBox txtTo = new();
    private readonly NumericUpDown numPrice = new() { DecimalPlaces = 2, Maximum = 100000 };

    public OrderForm(Order o)
    {
        order = o;
        Text = "Sifariş";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(430, 400);

        string[] labels = { "Müştəri", "Kuryer", "Təsvir (nə çatdırılır)", "Haradan", "Hara", "Qiymət (AZN)", "Status" };
        Control[] inputs = { cbCustomer, cbCourier, txtDesc, txtFrom, txtTo, numPrice, cbStatus };
        for (int i = 0; i < labels.Length; i++)
        {
            Controls.Add(new Label { Text = labels[i], Left = 15, Top = 22 + i * 45, Width = 140 });
            inputs[i].SetBounds(165, 18 + i * 45, 245, 25);
            Controls.Add(inputs[i]);
        }

        cbCustomer.DisplayMember = "FullName"; cbCustomer.ValueMember = "Id";
        cbCustomer.DataSource = DataStore.Customers.ToList();

        var couriers = new List<Courier> { new Courier { Id = 0, FullName = "— təyin edilməyib —" } };
        couriers.AddRange(DataStore.Couriers);
        cbCourier.DisplayMember = "FullName"; cbCourier.ValueMember = "Id";
        cbCourier.DataSource = couriers;

        cbStatus.DisplayMember = "Text"; cbStatus.ValueMember = "Key";
        cbStatus.DataSource = Enum.GetValues<OrderStatus>().Select(s => new { Key = s, Text = s.Az() }).ToList();

        if (o.CustomerId != 0) cbCustomer.SelectedValue = o.CustomerId;
        cbCourier.SelectedValue = o.CourierId;
        cbStatus.SelectedValue = o.Status;
        txtDesc.Text = o.Description;
        txtFrom.Text = o.FromAddress;
        txtTo.Text = o.ToAddress;
        numPrice.Value = o.Price;

        var ok = new Button { Text = "Yadda saxla", Left = 165, Top = 345, Width = 115 };
        var cancel = new Button { Text = "Ləğv et", Left = 295, Top = 345, Width = 115, DialogResult = DialogResult.Cancel };
        ok.Click += OkClick;
        Controls.Add(ok);
        Controls.Add(cancel);
        AcceptButton = ok;
        CancelButton = cancel;
    }

    private void OkClick(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDesc.Text) ||
            string.IsNullOrWhiteSpace(txtFrom.Text) ||
            string.IsNullOrWhiteSpace(txtTo.Text))
        {
            MessageBox.Show("Təsvir, haradan və hara sahələrini doldurun.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        order.CustomerId = (int)cbCustomer.SelectedValue;
        order.CourierId = (int)cbCourier.SelectedValue;
        order.Description = txtDesc.Text.Trim();
        order.FromAddress = txtFrom.Text.Trim();
        order.ToAddress = txtTo.Text.Trim();
        order.Price = numPrice.Value;

        var st = (OrderStatus)cbStatus.SelectedValue;
        if (order.CourierId != 0 && st == OrderStatus.New) st = OrderStatus.Assigned;
        if (order.CourierId == 0 && st is OrderStatus.Assigned or OrderStatus.OnTheWay or OrderStatus.Delivered)
            st = OrderStatus.New;
        order.Status = st;

        DialogResult = DialogResult.OK;
    }
}
