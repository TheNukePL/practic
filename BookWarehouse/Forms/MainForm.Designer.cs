namespace BookWarehouse.Forms;

partial class MainForm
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
            this.Text = "Складской учёт книг";
            this.ClientSize = new Size(1100, 660);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.pnlTop.Dock = DockStyle.Top;
            this.pnlTop.Height = 160;

            this.lblUser.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblUser.Location = new Point(10, 10);
            this.lblUser.Size = new Size(600, 25);

            this.lblDb.Location = new Point(950, 12);
            this.lblDb.Size = new Size(120, 22);

            this.txtSearch.Location = new Point(10, 45);
            this.txtSearch.Size = new Size(300, 24);

            this.btnSearch.Text = "Найти";
            this.btnSearch.Location = new Point(320, 44);
            this.btnSearch.Size = new Size(90, 26);

            this.cmbCategory.Location = new Point(430, 44);
            this.cmbCategory.Size = new Size(220, 24);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            this.btnAdd.Text = "Добавить";  this.btnAdd.Location = new Point(10, 90);  this.btnAdd.Size = new Size(110, 30);
            this.btnEdit.Text = "Изменить";  this.btnEdit.Location = new Point(130, 90); this.btnEdit.Size = new Size(110, 30);
            this.btnDelete.Text = "Удалить"; this.btnDelete.Location = new Point(250, 90); this.btnDelete.Size = new Size(110, 30);
            this.btnMovement.Text = "Движение"; this.btnMovement.Location = new Point(370, 90); this.btnMovement.Size = new Size(110, 30);
            this.btnReport.Text = "Отчёты";  this.btnReport.Location = new Point(490, 90); this.btnReport.Size = new Size(110, 30);
            this.btnDashboard.Text = "Дашборд"; this.btnDashboard.Location = new Point(610, 90); this.btnDashboard.Size = new Size(110, 30);
            this.btnUsers.Text = "Пользователи"; this.btnUsers.Location = new Point(730, 90); this.btnUsers.Size = new Size(130, 30);
            this.btnUsers.Visible = false;
            this.btnLogout.Text = "Выход"; this.btnLogout.Location = new Point(960, 90); this.btnLogout.Size = new Size(110, 30);

            this.pnlTop.Controls.Add(this.lblUser);
            this.pnlTop.Controls.Add(this.lblDb);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.btnSearch);
            this.pnlTop.Controls.Add(this.cmbCategory);
            this.pnlTop.Controls.Add(this.btnAdd);
            this.pnlTop.Controls.Add(this.btnEdit);
            this.pnlTop.Controls.Add(this.btnDelete);
            this.pnlTop.Controls.Add(this.btnMovement);
            this.pnlTop.Controls.Add(this.btnReport);
            this.pnlTop.Controls.Add(this.btnDashboard);
            this.pnlTop.Controls.Add(this.btnUsers);
            this.pnlTop.Controls.Add(this.btnLogout);

            this.lblTotals.Dock = DockStyle.Bottom;
            this.lblTotals.Height = 30;
            this.lblTotals.TextAlign = ContentAlignment.MiddleLeft;
            this.lblTotals.Padding = new Padding(10, 0, 0, 0);

            this.dgvBooks.Dock = DockStyle.Fill;
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.AllowUserToAddRows = false;
            this.dgvBooks.AllowUserToDeleteRows = false;
            this.dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.MultiSelect = false;
            this.dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.lblTotals);
            this.Controls.Add(this.pnlTop);
            this.Load += MainForm_Load;
            this.btnSearch.Click += btnSearch_Click;
            this.txtSearch.KeyDown += txtSearch_KeyDown;
            this.cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            this.btnAdd.Click += btnAdd_Click;
            this.btnEdit.Click += btnEdit_Click;
            this.btnDelete.Click += btnDelete_Click;
            this.btnMovement.Click += btnMovement_Click;
            this.btnReport.Click += btnReport_Click;
            this.btnDashboard.Click += btnDashboard_Click;
            this.btnUsers.Click += btnUsers_Click;
            this.btnLogout.Click += btnLogout_Click;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    #endregion

    private Panel pnlTop = new Panel();
    private Label lblUser = new Label();
    private Label lblDb = new Label();
    private TextBox txtSearch = new TextBox();
    private Button btnSearch = new Button();
    private ComboBox cmbCategory = new ComboBox();
    private Button btnAdd = new Button();
    private Button btnEdit = new Button();
    private Button btnDelete = new Button();
    private Button btnMovement = new Button();
    private Button btnReport = new Button();
    private Button btnDashboard = new Button();
    private Button btnUsers = new Button();
    private Button btnLogout = new Button();
    private DataGridView dgvBooks = new DataGridView();
    private Label lblTotals = new Label();
}
