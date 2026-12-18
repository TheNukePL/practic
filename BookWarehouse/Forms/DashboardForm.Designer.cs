namespace BookWarehouse.Forms;

partial class DashboardForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }
    #region Windows Forms Designer generated code

    private void InitializeComponent()
    {
            this.Text = "Показатели склада";
            this.BackColor = Color.FromArgb(30, 34, 45);
            this.ForeColor = Color.White;
            this.KeyPreview = true;

            this.lblTitlesCaption.Text = "НАЗВАНИЙ КНИГ";
            this.lblTitlesCaption.Location = new Point(40, 50); this.lblTitlesCaption.Size = new Size(260, 30);
            this.lblTitlesValue.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            this.lblTitlesValue.ForeColor = Color.LightSkyBlue;
            this.lblTitlesValue.Location = new Point(40, 85); this.lblTitlesValue.Size = new Size(260, 60);
            this.Controls.Add(this.lblTitlesCaption); this.Controls.Add(this.lblTitlesValue);

            this.lblCopiesCaption.Text = "ЭКЗЕМПЛЯРОВ";
            this.lblCopiesCaption.Location = new Point(340, 50); this.lblCopiesCaption.Size = new Size(260, 30);
            this.lblCopiesValue.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            this.lblCopiesValue.ForeColor = Color.LightGreen;
            this.lblCopiesValue.Location = new Point(340, 85); this.lblCopiesValue.Size = new Size(260, 60);
            this.Controls.Add(this.lblCopiesCaption); this.Controls.Add(this.lblCopiesValue);

            this.lblValueCaption.Text = "СТОИМОСТЬ СКЛАДА";
            this.lblValueCaption.Location = new Point(640, 50); this.lblValueCaption.Size = new Size(300, 30);
            this.lblValueValue.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            this.lblValueValue.ForeColor = Color.Khaki;
            this.lblValueValue.Location = new Point(640, 85); this.lblValueValue.Size = new Size(320, 60);
            this.Controls.Add(this.lblValueCaption); this.Controls.Add(this.lblValueValue);

            this.lblLowCaption.Text = "Требуют заказа";
            this.lblLowCaption.Location = new Point(40, 180); this.lblLowCaption.Size = new Size(400, 30);
            this.lblLowCaption.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.Controls.Add(this.lblLowCaption);

            this.dgvLow.Location = new Point(40, 215); this.dgvLow.Size = new Size(920, 380);
            this.dgvLow.ReadOnly = true; this.dgvLow.AllowUserToAddRows = false;
            this.dgvLow.BackgroundColor = Color.FromArgb(40, 45, 58);
            this.dgvLow.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLow.AutoGenerateColumns = false;
            this.dgvLow.Columns.Add("cTitle", "Название");
            this.dgvLow.Columns["cTitle"].DataPropertyName = "Title";
            this.dgvLow.Columns.Add("cAuthors", "Авторы");
            this.dgvLow.Columns["cAuthors"].DataPropertyName = "AuthorsText";
            this.dgvLow.Columns.Add("cQty", "Остаток");
            this.dgvLow.Columns["cQty"].DataPropertyName = "Quantity";
            this.dgvLow.Columns.Add("cMin", "Минимум");
            this.dgvLow.Columns["cMin"].DataPropertyName = "MinQuantity";
            this.dgvLow.Columns.Add("cShelf", "Полка");
            this.dgvLow.Columns["cShelf"].DataPropertyName = "Shelf";
            this.Controls.Add(this.dgvLow);

            this.lblStatus.Location = new Point(40, 610); this.lblStatus.Size = new Size(600, 25);
            this.Controls.Add(this.lblStatus);

            this.btnRefresh.Text = "Обновить"; this.btnRefresh.Location = new Point(800, 620);
            this.btnRefresh.Size = new Size(120, 34);
            this.Controls.Add(this.btnRefresh);

            this.btnClose.Text = "Закрыть"; this.btnClose.Location = new Point(940, 620);
            this.btnClose.Size = new Size(120, 34);
            this.Controls.Add(this.btnClose);

            this.tmrRefresh.Interval = 30000;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    #endregion

    private Label lblTitlesCaption = new Label();
    private Label lblTitlesValue = new Label();
    private Label lblCopiesCaption = new Label();
    private Label lblCopiesValue = new Label();
    private Label lblValueCaption = new Label();
    private Label lblValueValue = new Label();
    private Label lblLowCaption = new Label();
    private DataGridView dgvLow = new DataGridView();
    private Label lblStatus = new Label();
    private Button btnRefresh = new Button();
    private Button btnClose = new Button();
    private System.Windows.Forms.Timer tmrRefresh = new System.Windows.Forms.Timer();
}
