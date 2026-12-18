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
        Load += async (_, _) => await LoadJournalAsync();
        btnApply.Click += btnApply_Click;
    }

    private void ShowBook()
    {
        lblBook.Text = $"{_book.Title} ({_book.AuthorsText})";
        lblStock.Text = $"Остаток: {_book.Quantity} шт. (минимум {_book.MinQuantity})";
    }

    private async Task LoadJournalAsync()
    {
        dgvJournal.AutoGenerateColumns = false;   // столбцы заданы в конструкторе
        dgvJournal.DataSource = await _movements.GetByBookAsync(_book.Id);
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

        btnApply.Enabled = false;
        try
        {
            var movement = new StockMovement
            {
                BookId = _book.Id,
                UserId = _user.Id,
                Type = type,
                Quantity = (int)nudQty.Value,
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