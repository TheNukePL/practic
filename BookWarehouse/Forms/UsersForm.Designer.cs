namespace BookWarehouse.Forms;

partial class UsersForm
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
            this.Text = "Управление пользователями";
            this.ClientSize = new Size(720, 540);
            this.StartPosition = FormStartPosition.CenterParent;

            Label lbl = new Label { Text = "Логин:", Location = new Point(15, 20), Size = new Size(90, 22) }; this.Controls.Add(lbl);
            this.txtLogin.Location = new Point(110, 17); this.txtLogin.Size = new Size(150, 24); this.Controls.Add(this.txtLogin);
            lbl = new Label { Text = "ФИО:", Location = new Point(270, 20), Size = new Size(60, 22) }; this.Controls.Add(lbl);
            this.txtFullName.Location = new Point(335, 17); this.txtFullName.Size = new Size(200, 24); this.Controls.Add(this.txtFullName);
            lbl = new Label { Text = "Роль:", Location = new Point(15, 55), Size = new Size(90, 22) }; this.Controls.Add(lbl);
            this.cmbRole.Location = new Point(110, 52); this.cmbRole.Size = new Size(150, 24);
            this.cmbRole.DropDownStyle = ComboBoxStyle.DropDownList; this.Controls.Add(this.cmbRole);
            lbl = new Label { Text = "Пароль:", Location = new Point(270, 55), Size = new Size(60, 22) }; this.Controls.Add(lbl);
            this.txtPassword.Location = new Point(335, 52); this.txtPassword.Size = new Size(200, 24);
            this.txtPassword.UseSystemPasswordChar = true; this.Controls.Add(this.txtPassword);

            this.btnAdd.Text = "Добавить"; this.btnAdd.Location = new Point(550, 15);
            this.btnAdd.Size = new Size(140, 30); this.Controls.Add(this.btnAdd);
            this.btnToggle.Text = "Включить/Отключить"; this.btnToggle.Location = new Point(550, 52);
            this.btnToggle.Size = new Size(140, 30); this.Controls.Add(this.btnToggle);

            this.dgvUsers.Location = new Point(15, 95); this.dgvUsers.Size = new Size(675, 420);
            this.dgvUsers.ReadOnly = true; this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.Columns.Add("Id", "Id");
            this.dgvUsers.Columns.Add("Login", "Логин");
            this.dgvUsers.Columns.Add("FullName", "ФИО");
            this.dgvUsers.Columns.Add("Role", "Роль");
            this.dgvUsers.Columns.Add("Active", "Статус");
            this.Controls.Add(this.dgvUsers);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    #endregion

    private TextBox txtLogin = new TextBox();
    private TextBox txtFullName = new TextBox();
    private ComboBox cmbRole = new ComboBox();
    private TextBox txtPassword = new TextBox();
    private Button btnAdd = new Button();
    private Button btnToggle = new Button();
    private DataGridView dgvUsers = new DataGridView();
}
