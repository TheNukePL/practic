namespace BookWarehouse;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var login = new BookWarehouse.Forms.LoginForm();
        if (login.ShowDialog() != DialogResult.OK || login.CurrentUser == null)
            return;                                   // отмена или три неудачные попытки

        Application.Run(new BookWarehouse.Forms.MainForm(login.CurrentUser));
    }
}