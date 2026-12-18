using Npgsql;
using BookWarehouse.Data;
using BookWarehouse.Models;

namespace BookWarehouse.Forms;

public partial class MovementForm : Form
{
    private readonly MovementRepository _movements = new();
    private readonly BookRepository _books = new();
    private Book _book;
    private readonly AppUser _user;

    public MovementForm(Book book, AppUser user)
    {
        // Защита «в глубину»: даже если кнопку включили по ошибке, форма не откроется
        AccessGuard.Require(user.CanMakeMovements, "оформление движения товара");
        InitializeComponent();                    // код дизайнера форм
        _book = book;
        _user = user;

        Text = $"Движение товара: {book.Title}";
        ShowBook();

        // Таблица журнала: привязки под фактические свойства StockMovement
        dgvJournal.AutoGenerateColumns = false;
        dgvJournal.Visible = true;
        dgvJournal.BringToFront();
        dgvJournal.DefaultCellStyle.ForeColor = SystemColors.ControlText;
        dgvJournal.DefaultCellStyle.BackColor = SystemColors.Window;
        dgvJournal.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
        dgvJournal.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
        dgvJournal.EnableHeadersVisualStyles = false;

        SetColumnBinding("colDate",    "Date");
        SetColumnBinding("colType",    "TypeText");
        SetColumnBinding("colQty",     "Quantity");
        SetColumnBinding("colUser",    "UserName");
        SetColumnBinding("colComment", "Comment");

        Load += async (_, _) => await LoadJournalAsync();
        btnApply.Click += btnApply_Click;
    }

    private void SetColumnBinding(string colName, string prop)
    {
        if (dgvJournal.Columns[colName] is DataGridViewColumn col)
            col.DataPropertyName = prop;
        else
            System.Diagnostics.Debug.WriteLine(
                $"[dgvJournal] Колонка '{colName}' не найдена в дизайнере!");
    }

    private void ShowBook()
    {
        lblBook.Text  = $"{_book.Title} ({_book.AuthorsText})";
        lblStock.Text = $"Остаток: {_book.Quantity} шт. (минимум {_book.MinQuantity})";
    }

    private async Task LoadJournalAsync()
    {
        var rows = await _movements.GetByBookAsync(_book.Id);

        dgvJournal.SuspendLayout();
        dgvJournal.DataSource = rows;
        dgvJournal.ResumeLayout();
        dgvJournal.Refresh();
        dgvJournal.Invalidate(true);
        dgvJournal.Update();
    }

    private async void btnApply_Click(object? sender, EventArgs e)
    {
        // Полиморфизм по типу операции: SelectedIndex → значение перечисления
        MovementType type = cmbType.SelectedIndex switch
        {
            0 => MovementType.In,
            1 => MovementType.Out,
            _ => MovementType.WriteOff
        };

        int qty = (int)nudQty.Value;
        if (qty <= 0)
        {
            MessageBox.Show("Количество должно быть больше нуля.",
                "Проверка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnApply.Enabled = false;
        try
        {
            var movement = new StockMovement
            {
                BookId  = _book.Id,
                UserId  = _user.Id,
                Type    = type,
                Quantity = qty,
                Comment = txtComment.Text.Trim()
            };

            await _movements.AddAsync(movement);  // остаток пересчитает триггер

            Book? fresh = await _books.GetByIdAsync(_book.Id);
            if (fresh != null) _book = fresh;
            ShowBook();                           // новый остаток на форме
            await LoadJournalAsync();             // новая строка в журнале
            txtComment.Clear();
        }
        catch (PostgresException ex) when (ex.SqlState == "P0001")
        {   // RAISE EXCEPTION триггера: нехватка товара и т. п.
            MessageBox.Show(ex.MessageText, "Операция отклонена",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (PostgresException ex) when (ex.SqlState == "23514")
        {   // CHECK-ограничение (если триггер оформлен как CHECK)
            MessageBox.Show(ex.MessageText, "Операция отклонена",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentException ex)
        {   // например, Quantity <= 0 из сеттера StockMovement
            MessageBox.Show(ex.Message, "Проверка ввода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnApply.Enabled = true;
        }
    }
}
