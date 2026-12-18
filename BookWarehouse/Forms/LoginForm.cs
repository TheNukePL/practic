using BookWarehouse.Data;
using BookWarehouse.Models;

namespace BookWarehouse.Forms;

public partial class LoginForm : Form
{
    private const int MaxAttempts = 3;

    private readonly UserRepository _users = new();
    private int _attempts;

    public AppUser? CurrentUser { get; private set; }

    public LoginForm()
    {
        InitializeComponent();                    // код дизайнера форм
        AcceptButton = btnLogin;                  // Enter = «Войти»
    }

    private async void LoginForm_Load(object? sender, EventArgs e)
    {
        bool ok = await Db.CheckAsync();
        lblDb.Text = ok ? "БД: Open" : "БД: Closed";
        lblDb.ForeColor = ok ? Color.Green : Color.Red;
        btnLogin.Enabled = ok;                    // нет связи с БД — вход заблокирован
        if (!ok)
            lblError.Text = "Нет подключения к базе данных. Проверьте appsettings.json.";
    }

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        // 1. Проверка заполнения полей (ромб «Поля заполнены?» схемы Б)
        if (string.IsNullOrWhiteSpace(txtLogin.Text) ||
            string.IsNullOrEmpty(txtPassword.Text))
        {
            lblError.Text = "Введите логин и пароль";
            return;
        }

        btnLogin.Enabled = false;                 // защита от двойного нажатия
        try
        {
            // 2. Запрос к БД с хэшем пароля (ромб «Запись найдена?»)
            AppUser? user = await _users.AuthenticateAsync(
                txtLogin.Text.Trim(), txtPassword.Text);
            if (user != null)
            {
                CurrentUser = user;               // объект роли создан фабрикой
                DialogResult = DialogResult.OK;
                return;
            }

            // 3. Неудача: счётчик попыток
            _attempts++;
            if (_attempts >= MaxAttempts)
            {
                MessageBox.Show("Превышено число попыток входа.", "Доступ запрещён",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                DialogResult = DialogResult.Cancel;
                return;
            }
            lblError.Text = "Неверный логин или пароль. Осталось попыток: " +
                            (MaxAttempts - _attempts);
            txtPassword.Clear();
            txtPassword.Focus();
        }
        catch (Exception ex)
        {
            lblError.Text = "Ошибка подключения: " + ex.Message;
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }
}