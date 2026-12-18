namespace BookWarehouse.Forms;

partial class BookEditForm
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
            this.ClientSize = new Size(580, 560);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;

            Label lbl;
            lbl = new Label { Text = "ISBN:", Location = new Point(20, 25), Size = new Size(120, 22) }; this.Controls.Add(lbl);
            this.txtIsbn.Location = new Point(150, 22); this.txtIsbn.Size = new Size(390, 24); this.Controls.Add(this.txtIsbn);
            lbl = new Label { Text = "Название:", Location = new Point(20, 60), Size = new Size(120, 22) }; this.Controls.Add(lbl);
            this.txtTitle.Location = new Point(150, 57); this.txtTitle.Size = new Size(390, 24); this.Controls.Add(this.txtTitle);
            lbl = new Label { Text = "Издательство:", Location = new Point(20, 95), Size = new Size(120, 22) }; this.Controls.Add(lbl);
            this.cmbPublisher.Location = new Point(150, 92); this.cmbPublisher.Size = new Size(250, 24);
            this.cmbPublisher.DropDownStyle = ComboBoxStyle.DropDownList; this.Controls.Add(this.cmbPublisher);
            lbl = new Label { Text = "Категория:", Location = new Point(20, 130), Size = new Size(120, 22) }; this.Controls.Add(lbl);
            this.cmbCategory.Location = new Point(150, 127); this.cmbCategory.Size = new Size(250, 24);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList; this.Controls.Add(this.cmbCategory);
            lbl = new Label { Text = "Авторы (отметьте):", Location = new Point(20, 165), Size = new Size(200, 22) }; this.Controls.Add(lbl);
            this.clbAuthors.Location = new Point(20, 190); this.clbAuthors.Size = new Size(520, 150);
            this.clbAuthors.CheckOnClick = true; this.Controls.Add(this.clbAuthors);
            lbl = new Label { Text = "Год издания:", Location = new Point(20, 350), Size = new Size(120, 22) }; this.Controls.Add(lbl);
            this.nudYear.Location = new Point(150, 347); this.nudYear.Size = new Size(100, 24);
            this.nudYear.Minimum = 1800; this.nudYear.Maximum = 2100; this.Controls.Add(this.nudYear);
            lbl = new Label { Text = "Цена, руб.:", Location = new Point(280, 350), Size = new Size(120, 22) }; this.Controls.Add(lbl);
            this.nudPrice.Location = new Point(410, 347); this.nudPrice.Size = new Size(130, 24);
            this.nudPrice.DecimalPlaces = 2; this.nudPrice.Minimum = 0.01M; this.nudPrice.Maximum = 1000000M; this.Controls.Add(this.nudPrice);
            lbl = new Label { Text = "Остаток, шт.:", Location = new Point(20, 385), Size = new Size(120, 22) }; this.Controls.Add(lbl);
            this.nudQty.Location = new Point(150, 382); this.nudQty.Size = new Size(100, 24);
            this.nudQty.Minimum = 0; this.nudQty.Maximum = 100000; this.Controls.Add(this.nudQty);
            lbl = new Label { Text = "Минимум, шт.:", Location = new Point(280, 385), Size = new Size(120, 22) }; this.Controls.Add(lbl);
            this.nudMin.Location = new Point(410, 382); this.nudMin.Size = new Size(100, 24);
            this.nudMin.Minimum = 0; this.nudMin.Maximum = 100000; this.Controls.Add(this.nudMin);
            lbl = new Label { Text = "Полка:", Location = new Point(20, 420), Size = new Size(120, 22) }; this.Controls.Add(lbl);
            this.txtShelf.Location = new Point(150, 417); this.txtShelf.Size = new Size(100, 24); this.Controls.Add(this.txtShelf);
            this.lblQtyHint.Location = new Point(20, 450); this.lblQtyHint.Size = new Size(520, 22);
            this.lblQtyHint.ForeColor = Color.DimGray; this.Controls.Add(this.lblQtyHint);
            this.btnSave.Text = "Сохранить"; this.btnSave.Location = new Point(150, 490);
            this.btnSave.Size = new Size(160, 32); this.Controls.Add(this.btnSave);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    #endregion

    private TextBox txtIsbn = new TextBox();
    private TextBox txtTitle = new TextBox();
    private ComboBox cmbPublisher = new ComboBox();
    private ComboBox cmbCategory = new ComboBox();
    private CheckedListBox clbAuthors = new CheckedListBox();
    private NumericUpDown nudYear = new NumericUpDown();
    private NumericUpDown nudPrice = new NumericUpDown();
    private NumericUpDown nudQty = new NumericUpDown();
    private NumericUpDown nudMin = new NumericUpDown();
    private TextBox txtShelf = new TextBox();
    private Label lblQtyHint = new Label();
    private Button btnSave = new Button();
}
