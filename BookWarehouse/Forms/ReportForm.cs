using System.Text;
using BookWarehouse.Models;

namespace BookWarehouse.Forms;

public partial class ReportForm : Form
{
    private readonly Book[] _books;    // массив — вход алгоритма
    private readonly Report[] _reports = { new LowStockReport(), new InventoryReport() };

    public ReportForm(Book[] books)
    {
        InitializeComponent();                    // код дизайнера форм
        _books = books;
        Load += ReportForm_Load;
        btnSave.Click += btnSave_Click;
    }

    private void ReportForm_Load(object? sender, EventArgs e)
    {
        foreach (Report r in _reports)            // цикл по массиву объектов
            cmbReport.Items.Add(r.Title);
        cmbReport.SelectedIndex = 0;
        BuildReport();
        // перерисовать отчёт при смене типа
        cmbReport.SelectedIndexChanged += (_, _) => BuildReport();
    }

    // Полиморфный вызов: Build одинаков, а Include/Format у каждого отчёта свои
    private void BuildReport() =>
        txtReport.Text = _reports[cmbReport.SelectedIndex].Build(_books);

    private void btnSave_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Filter = "Текстовый файл (*.txt)|*.txt",
            FileName = $"report_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            File.WriteAllText(dlg.FileName, txtReport.Text, Encoding.UTF8);
    }
}