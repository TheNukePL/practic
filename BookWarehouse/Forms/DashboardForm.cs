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
            dgvLow.DataSource = null;
            dgvLow.DataSource = low;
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