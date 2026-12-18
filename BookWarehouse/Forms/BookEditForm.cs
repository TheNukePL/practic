using Npgsql;
using BookWarehouse.Data;
using BookWarehouse.Models;

namespace BookWarehouse.Forms;

public partial class BookEditForm : Form
{
    private readonly Book? _source;
    private readonly BookRepository _books = new();
    private readonly LookupRepository _lookup = new();

    public BookEditForm(Book? source)
    {
        InitializeComponent();                    // код дизайнера форм
        _source = source;
        Text = source == null ? "Добавление книги" : "Изменение книги";
        Load += BookEditForm_Load;
        btnSave.Click += btnSave_Click;
    }

    private async void BookEditForm_Load(object? sender, EventArgs e)
    {
        try
        {
            // Справочники + список авторов с флажками (вариант 2)
            clbAuthors.Items.Clear();
            foreach (LookupItem a in await _lookup.GetAuthorsAsync())
                clbAuthors.Items.Add(a, false);
            Bind(cmbPublisher, await _lookup.GetPublishersAsync());
            Bind(cmbCategory, await _lookup.GetCategoriesAsync());
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось загрузить справочники: " + ex.Message,
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        if (_source == null) return;              // режим добавления
        txtIsbn.Text = _source.Isbn;
        txtTitle.Text = _source.Title;
        nudYear.Value = _source.Year;
        nudPrice.Value = _source.Price;
        nudQty.Value = _source.Quantity;
        nudMin.Value = _source.MinQuantity;
        txtShelf.Text = _source.Shelf;
        nudQty.Enabled = false;                   // остаток — только через движение
        lblQtyHint.Text = "Остаток меняется операциями «Движение товара»";

        // отметить существующих авторов книги
        for (int i = 0; i < clbAuthors.Items.Count; i++)
        {
            int id = ((LookupItem)clbAuthors.Items[i]).Id;
            if (_source.Authors.Any(a => a.Id == id))
                clbAuthors.SetItemChecked(i, true);
        }
    }

    private static void Bind(ComboBox box, List<LookupItem> items)
    {
        box.DataSource = items;
        box.ValueMember = "Id";
        box.DisplayMember = "Name";
        box.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txtIsbn.Text))
            {
                MessageBox.Show("Введите ISBN", "Проверьте данные",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (clbAuthors.CheckedItems.Count == 0)
            {
                MessageBox.Show("Отметьте хотя бы одного автора", "Проверьте данные",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Сеттеры класса Book проверяют значения и бросают ArgumentException
            var book = new Book
            {
                Id = _source?.Id ?? 0,
                Isbn = txtIsbn.Text.Trim(),
                Title = txtTitle.Text,
                PublisherId = (int)cmbPublisher.SelectedValue!,
                CategoryId = (int)cmbCategory.SelectedValue!,
                Year = (int)nudYear.Value,
                Price = nudPrice.Value,
                Quantity = (int)nudQty.Value,
                MinQuantity = (int)nudMin.Value,
                Shelf = txtShelf.Text.Trim(),
                Authors = clbAuthors.CheckedItems.Cast<LookupItem>()
                            .Select(i => new Author(i.Id, i.Name)).ToList()
            };

            if (_source == null) await _books.AddAsync(book);   // транзакция
            else await _books.UpdateAsync(book);                // пересохранение

            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Проверьте данные",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")  // UNIQUE
        {
            MessageBox.Show("Книга с таким ISBN уже существует.", "Дубликат",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}