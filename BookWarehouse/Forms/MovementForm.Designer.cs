namespace BookWarehouse.Forms;

partial class MovementForm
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
            this.ClientSize = new Size(660, 580);
            this.StartPosition = FormStartPosition.CenterParent;

            this.lblBook.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblBook.Location = new Point(15, 12); this.lblBook.Size = new Size(620, 22);
            this.lblStock.Location = new Point(15, 40); this.lblStock.Size = new Size(620, 22);

            Label lbl = new Label { Text = "Тип операции:", Location = new Point(15, 75), Size = new Size(110, 22) };
            this.Controls.Add(lbl);
            this.cmbType.Location = new Point(135, 72); this.cmbType.Size = new Size(160, 24);
            this.cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbType.Items.AddRange(new object[] { "Приход", "Расход", "Списание" });
            this.cmbType.SelectedIndex = 0;
            this.Controls.Add(this.cmbType);

            lbl = new Label { Text = "Количество:", Location = new Point(320, 75), Size = new Size(90, 22) };
            this.Controls.Add(lbl);
            this.nudQty.Location = new Point(415, 72); this.nudQty.Size = new Size(90, 24);
            this.nudQty.Minimum = 1; this.nudQty.Maximum = 100000; this.nudQty.Value = 1;
            this.Controls.Add(this.nudQty);

            lbl = new Label { Text = "Комментарий:", Location = new Point(15, 110), Size = new Size(110, 22) };
            this.Controls.Add(lbl);
            this.txtComment.Location = new Point(135, 107); this.txtComment.Size = new Size(370, 24);
            this.Controls.Add(this.txtComment);

            this.btnApply.Text = "Провести"; this.btnApply.Location = new Point(520, 106);
            this.btnApply.Size = new Size(115, 28);
            this.Controls.Add(this.btnApply);

            this.dgvJournal.Location = new Point(15, 150); this.dgvJournal.Size = new Size(620, 410);
            this.dgvJournal.ReadOnly = true; this.dgvJournal.AllowUserToAddRows = false;
            this.dgvJournal.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvJournal.AutoGenerateColumns = false;
            this.dgvJournal.Columns.Add("cDate", "Дата");
            this.dgvJournal.Columns["cDate"].DataPropertyName = "Date";
            this.dgvJournal.Columns["cDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
            this.dgvJournal.Columns.Add("cType", "Операция");
            this.dgvJournal.Columns["cType"].DataPropertyName = "TypeText";
            this.dgvJournal.Columns.Add("cQty", "Кол-во");
            this.dgvJournal.Columns["cQty"].DataPropertyName = "Quantity";
            this.dgvJournal.Columns.Add("cUser", "Кто оформил");
            this.dgvJournal.Columns["cUser"].DataPropertyName = "UserName";
            this.dgvJournal.Columns.Add("cComment", "Комментарий");
            this.dgvJournal.Columns["cComment"].DataPropertyName = "Comment";
            this.Controls.Add(this.dgvJournal);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    #endregion

    private Label lblBook = new Label();
    private Label lblStock = new Label();
    private ComboBox cmbType = new ComboBox();
    private NumericUpDown nudQty = new NumericUpDown();
    private TextBox txtComment = new TextBox();
    private Button btnApply = new Button();
    private DataGridView dgvJournal = new DataGridView();
}
