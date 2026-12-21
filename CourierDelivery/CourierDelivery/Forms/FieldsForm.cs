namespace CourierDelivery.Forms;

/// <summary>Müştəri və kuryer üçün universal giriş pəncərəsi (bir neçə mətn sahəsi).</summary>
public class FieldsForm : Form
{
    private readonly TextBox[] boxes;

    public string[] Values => boxes.Select(b => b.Text.Trim()).ToArray();

    public FieldsForm(string title, string[] labels, string[] values = null)
    {
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(390, 30 + labels.Length * 40 + 60);

        boxes = new TextBox[labels.Length];
        for (int i = 0; i < labels.Length; i++)
        {
            Controls.Add(new Label { Text = labels[i], Left = 15, Top = 28 + i * 40, Width = 120 });
            boxes[i] = new TextBox { Left = 140, Top = 25 + i * 40, Width = 230, Text = values?[i] ?? "" };
            Controls.Add(boxes[i]);
        }

        int y = 30 + labels.Length * 40 + 10;
        var ok = new Button { Text = "Yadda saxla", Left = 140, Top = y, Width = 110 };
        var cancel = new Button { Text = "Ləğv et", Left = 260, Top = y, Width = 110, DialogResult = DialogResult.Cancel };
        ok.Click += (s, e) =>
        {
            if (Values.Any(string.IsNullOrWhiteSpace))
            {
                MessageBox.Show("Bütün sahələri doldurun.", "Diqqət", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult = DialogResult.OK;
        };
        Controls.Add(ok);
        Controls.Add(cancel);
        AcceptButton = ok;
        CancelButton = cancel;
    }
}
