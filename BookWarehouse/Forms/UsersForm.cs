using Npgsql;
using BookWarehouse.Data;
using BookWarehouse.Models;

namespace BookWarehouse.Forms;

public partial class UsersForm : Form
{
    private const int MinLoginLength = 3;
    private const int MinPasswordLength = 6;

    private readonly UserRepository _users = new();
    private readonly LookupRepository _lookup = new();
    private readonly Administrator _admin;

    public UsersForm(Administrator admin)
    {
        // Только администратору: защита «в глубину» в конструкторе
        AccessGuard.Require(admin.CanManageUsers, "управление пользователями");
        InitializeComponent();                    // код дизайнера форм
        _admin = admin;
        Load += UsersForm_Load;
        btnAdd.Click += btnAddUser_Click;
        btnToggle.Click += btnToggle_Click;
    }

    private async void UsersForm_Load(object? sender, EventArgs e)
    {
        Bind(cmbRole, await _lookup.GetRolesAsync());
        await LoadUsersAsync();
    }

    private static void Bind(ComboBox box, List<LookupItem> items)
    {
        box.DataSource = items;
        box.ValueMember = "Id";
        box.DisplayMember = "Name";
        box.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    private async Task LoadUsersAsync()
    {
        var users = await _users.GetAllAsync();
        dgvUsers.Rows.Clear();
        foreach (var u in users)
            dgvUsers.Rows.Add(u.Id, u.Login, u.FullName,
                u.Role, u.Active ? "активен" : "отключён");
    }

    private async void btnAddUser_Click(object? sender, EventArgs e)
    {
        string login = txtLogin.Text.Trim();
        string name = txtFullName.Text.Trim();

        if (login.Length < MinLoginLength || name.Length == 0)
        {
            MessageBox.Show("Укажите логин (от 3 символов) и ФИО.",
                "Проверьте данные", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (txtPassword.Text.Length < MinPasswordLength)
        {
            MessageBox.Show($"Пароль должен содержать не менее " +
                            $"{MinPasswordLength} символов.", "Слабый пароль",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            await _users.AddAsync(login, name, txtPassword.Text,
                (int)cmbRole.SelectedValue!);
            txtLogin.Clear(); txtFullName.Clear(); txtPassword.Clear();
            await LoadUsersAsync();
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            MessageBox.Show("Такой логин уже занят.", "Дубликат",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void btnToggle_Click(object? sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow?.Cells[0].Value is not int userId) return;
        if (userId == _admin.Id)
        {
            MessageBox.Show("Нельзя отключить собственную учётную запись.",
                "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        // признак «активен» в 5-й колонке: активен → отключить, иначе включить
        bool isActive = dgvUsers.CurrentRow?.Cells[4].Value?.ToString() == "активен";
        await _users.SetActiveAsync(userId, !isActive);
        await LoadUsersAsync();
    }
}