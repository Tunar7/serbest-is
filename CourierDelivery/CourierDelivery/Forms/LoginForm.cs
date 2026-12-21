namespace CourierDelivery.Forms;

public class LoginForm : Form
{
    private readonly TextBox txtUser = new() { Text = "admin" };
    private readonly TextBox txtPass = new() { UseSystemPasswordChar = true };

    public LoginForm()
    {
        Text = "Giriş";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false; MinimizeBox = false;
        ClientSize = new Size(320, 170);

        Controls.Add(new Label { Text = "İstifadəçi adı:", Left = 20, Top = 25, Width = 100 });
        Controls.Add(new Label { Text = "Şifrə:", Left = 20, Top = 65, Width = 100 });
        txtUser.SetBounds(125, 22, 170, 25);
        txtPass.SetBounds(125, 62, 170, 25);
        Controls.Add(txtUser);
        Controls.Add(txtPass);

        var btnLogin = new Button { Text = "Daxil ol", Left = 125, Top = 110, Width = 80 };
        var btnCancel = new Button { Text = "Çıxış", Left = 215, Top = 110, Width = 80, DialogResult = DialogResult.Cancel };
        btnLogin.Click += (s, e) =>
        {
            if (txtUser.Text == "admin" && txtPass.Text == "1234")
                DialogResult = DialogResult.OK;
            else
                MessageBox.Show("İstifadəçi adı və ya şifrə yanlışdır.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        };
        Controls.Add(btnLogin);
        Controls.Add(btnCancel);
        AcceptButton = btnLogin;
        CancelButton = btnCancel;
    }
}
