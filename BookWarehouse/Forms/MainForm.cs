using Npgsql;
using BookWarehouse.Data;
using BookWarehouse.Models;
using BookWarehouse.Services;

namespace BookWarehouse.Forms;

public partial class MainForm : Form
{
    private readonly AppUser _user;
    private readonly BookRepository _books = new();
    private readonly LookupRepository _lookup = new();
    private List<Book> _current = new();

    public MainForm(AppUser user)
    {
        InitializeComponent();                    // код дизайнера форм
        _user = user;
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        lblUser.Text = _user.Greeting();
        ApplyRoleAccess();                        // права роли (полиморфизм)
        ConfigureGrid();

        var cats = await _lookup.GetCategoriesAsync();
        cats.Insert(0, new LookupItem(0, "Все категории"));
        cmbCategory.DataSource = cats;
        cmbCategory.ValueMember = "Id";
        cmbCategory.DisplayMember = "Name";

        bool ok = await Db.CheckAsync();
        SetDbStatus(ok);
        if (ok) await LoadBooksAsync();
        else MessageBox.Show("Нет подключения к базе данных.", "БД: Closed",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    // Полиморфизм: форма не знает, какая именно роль — она спрашивает права
    private void ApplyRoleAccess()
    {
        btnAdd.Enabled      = _user.CanEditBooks;
        btnEdit.Enabled     = _user.CanEditBooks;
        btnDelete.Enabled   = _user.CanDeleteBooks;
        btnMovement.Enabled = _user.CanMakeMovements;
        btnReport.Enabled   = _user.CanViewReports;
        btnUsers.Visible    = _user.CanManageUsers;      // только администратору
    }

    private void ConfigureGrid()
    {
        dgvBooks.AutoGenerateColumns = false;
        dgvBooks.Columns.Clear();
        dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "ISBN", DataPropertyName = "Isbn", Width = 120 });
        dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Название", DataPropertyName = "Title", FillWeight = 40,
              AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Авторы", DataPropertyName = "AuthorsText", FillWeight = 30,
              AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Категория", DataPropertyName = "CategoryName", Width = 130 });
        dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Цена", DataPropertyName = "Price", Width = 80,
              DefaultCellStyle = { Format = "N2" } });
        dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Остаток", DataPropertyName = "Quantity", Width = 70 });
        dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Минимум", DataPropertyName = "MinQuantity", Width = 70 });
        dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            { HeaderText = "Полка", DataPropertyName = "Shelf", Width = 60 });
    }

    // Загрузка каталога (асинхронно, интерфейс не «замерзает»)
    private async Task LoadBooksAsync()
    {
        SetBusy(true);
        try
        {
            int categoryId = cmbCategory.SelectedValue is int id ? id : 0;
            _current = await _books.GetAllAsync(txtSearch.Text.Trim(), categoryId);
            dgvBooks.DataSource = null;
            dgvBooks.DataSource = _current;
            HighlightLowStock();

            // Структурные подпрограммы Algorithms работают с массивом
            Book[] arr = _current.ToArray();
            lblTotals.Text =
                $"Позиций: {arr.Length} | " +
                $"Экземпляров: {Algorithms.CountTotalQuantity(arr)} | " +
                $"Стоимость: {Algorithms.CalcStockValue(arr):N2} руб. | " +
                $"Низкий остаток: {Algorithms.CountLowStock(arr)}";
            SetDbStatus(true);
        }
        catch (Exception ex)
        {
            SetDbStatus(false);
            MessageBox.Show("Не удалось загрузить данные: " + ex.Message, "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void HighlightLowStock()
    {
        foreach (DataGridViewRow row in dgvBooks.Rows)
        {
            if (row.DataBoundItem is Book b && b.IsLowStock)
                row.DefaultCellStyle.BackColor = Color.MistyRose;
        }
    }

    // Блокировка панели управления на время операции с БД
    private void SetBusy(bool busy)
    {
        pnlTop.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private void SetDbStatus(bool open)
    {
        lblDb.Text = open ? "БД: Open" : "БД: Closed";
        lblDb.ForeColor = open ? Color.Green : Color.Red;
    }

    private bool TryRequire(bool allowed, string action)
    {
        try { AccessGuard.Require(allowed, action); return true; }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(ex.Message, "Доступ запрещён",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }

    private Book? SelectedBook =>
        dgvBooks.CurrentRow?.DataBoundItem as Book;

    // ---------- Поиск ----------
    private async void btnSearch_Click(object? sender, EventArgs e) =>
        await LoadBooksAsync();

    private async void txtSearch_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        await LoadBooksAsync();
    }

    private async void cmbCategory_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbCategory.SelectedValue is int) await LoadBooksAsync();
    }

    // ---------- Операции с каталогом ----------
    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!TryRequire(_user.CanEditBooks, "добавление книги")) return;
        using var form = new BookEditForm(null);
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadBooksAsync();
    }

    private async void btnEdit_Click(object? sender, EventArgs e)
    {
        if (!TryRequire(_user.CanEditBooks, "изменение книги")) return;
        Book? book = SelectedBook;
        if (book == null) return;
        using var form = new BookEditForm(book);
        if (form.ShowDialog(this) == DialogResult.OK)
            await LoadBooksAsync();
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!TryRequire(_user.CanDeleteBooks, "удаление книги")) return;
        Book? book = SelectedBook;
        if (book == null) return;

        var answer = MessageBox.Show($"Удалить книгу «{book.Title}»?", "Подтверждение",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (answer != DialogResult.Yes) return;

        try
        {
            await _books.DeleteAsync(book.Id);
            await LoadBooksAsync();
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {   // нарушение внешнего ключа: по книге есть движения
            MessageBox.Show("Нельзя удалить книгу: по ней есть движения товара.",
                "Удаление невозможно", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }

    private async void btnMovement_Click(object? sender, EventArgs e)
    {
        if (!TryRequire(_user.CanMakeMovements, "оформление движения товара")) return;
        Book? book = SelectedBook;
        if (book == null) return;
        using var form = new MovementForm(book, _user);
        form.ShowDialog(this);
        await LoadBooksAsync();                   // остаток мог измениться
    }

    private void btnReport_Click(object? sender, EventArgs e)
    {
        if (!TryRequire(_user.CanViewReports, "формирование отчёта")) return;
        using var form = new ReportForm(_current.ToArray());
        form.ShowDialog(this);
    }

    private void btnDashboard_Click(object? sender, EventArgs e)
    {
        using var form = new DashboardForm();
        form.ShowDialog(this);
    }

    private void btnUsers_Click(object? sender, EventArgs e)
    {
        if (_user is not Administrator admin)
        {   // защита «в глубину» на случай ошибки интерфейса
            AccessGuard.Require(false, "управление пользователями");
            return;
        }
        using var form = new UsersForm(admin);
        form.ShowDialog(this);
    }

    private void btnLogout_Click(object? sender, EventArgs e) => Close();
}