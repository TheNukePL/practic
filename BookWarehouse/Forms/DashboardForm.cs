using BookWarehouse.Data;
using BookWarehouse.Models;

namespace BookWarehouse.Forms;

public partial class DashboardForm : Form
{
    private readonly BookRepository _books = new();
    private bool _busy;

    public DashboardForm()
    {
        InitializeComponent();                    // код дизайнера форм
        AutoScaleMode = AutoScaleMode.Dpi;

        // --- Настройка таблицы низких остатков ---
        dgvLow.AutoGenerateColumns = false;
        dgvLow.Visible = true;
        dgvLow.BringToFront();

        // Явные стили, чтобы текст не сливался с фоном
        dgvLow.DefaultCellStyle.ForeColor = SystemColors.ControlText;
        dgvLow.DefaultCellStyle.BackColor = SystemColors.Window;
        dgvLow.DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText;
        dgvLow.DefaultCellStyle.SelectionBackColor = SystemColors.Highlight;
        dgvLow.EnableHeadersVisualStyles = false;

        SetColumnBinding("colTitle",    "Title");
        SetColumnBinding("colAuthors",  "Authors");
        SetColumnBinding("colStock",    "StockQuantity");
        SetColumnBinding("colMinStock", "MinStockLevel");
        SetColumnBinding("colShelf",    "Shelf");

        // Диагностика: какие колонки реально привязаны
        foreach (DataGridViewColumn col in dgvLow.Columns)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[dgvLow] {col.Name} -> '{col.DataPropertyName}'");
        }

        FormBorderStyle = FormBorderStyle.None;   // на весь экран
        WindowState = FormWindowState.Maximized;

        btnClose.Click += (_, _) => Close();
        btnRefresh.Click += async (_, _) => await RefreshAsync();
        tmrRefresh.Tick += async (_, _) => await RefreshAsync();

        Load += async (_, _) =>
        {
            await RefreshAsync();
            tmrRefresh.Start();                   // автообновление каждые 30 с
        };
    }

    private void SetColumnBinding(string colName, string prop)
    {
        if (dgvLow.Columns[colName] is DataGridViewColumn col)
            col.DataPropertyName = prop;
        else
            System.Diagnostics.Debug.WriteLine(
                $"[dgvLow] Колонка '{colName}' не найдена в дизайнере!");
    }

    private async Task RefreshAsync()
    {
        if (_busy) return;                        // не запускать обновление повторно
        _busy = true;
        btnRefresh.Enabled = false;               // блокировка на время обновления
        try
        {
            // Два независимых запроса выполняются одновременно
            var statsTask = _books.GetStatsAsync();
            var lowTask = _books.GetLowStockAsync();
            await Task.WhenAll(statsTask, lowTask);

            var (titles, copies, value) = await statsTask;
            lblTitlesValue.Text = titles.ToString("N0");
            lblCopiesValue.Text = copies.ToString("N0");
            lblValueValue.Text = $"{value:N0} руб.";

            List<Book> low = await lowTask;

            // Привязка без сброса в null + принудительная перерисовка
            dgvLow.SuspendLayout();
            dgvLow.DataSource = low;
            dgvLow.ResumeLayout();
            dgvLow.Refresh();
            dgvLow.Invalidate(true);
            dgvLow.Update();

            lblLowCaption.Text = $"Требуют заказа: {low.Count}";

            lblStatus.Text = $"БД: Open · обновлено {DateTime.Now:HH:mm:ss}";
            lblStatus.ForeColor = Color.Green;
        }
        catch (Exception ex)
        {
            lblStatus.Text = "БД: Closed — " + ex.Message;
            lblStatus.ForeColor = Color.Red;
        }
        finally
        {
            _busy = false;
            btnRefresh.Enabled = true;
        }
    }
}
