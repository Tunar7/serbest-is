using CourierDelivery.Data;
using CourierDelivery.Forms;

namespace CourierDelivery;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        DataStore.Load();

        using var login = new LoginForm();
        if (login.ShowDialog() == DialogResult.OK)
            Application.Run(new MainForm());
    }
}
