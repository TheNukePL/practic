namespace BookWarehouse.Forms;

partial class ReportForm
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
            this.Text = "Отчёты";
            this.ClientSize = new Size(680, 540);
            this.StartPosition = FormStartPosition.CenterParent;

            this.cmbReport.Location = new Point(15, 12); this.cmbReport.Size = new Size(380, 24);
            this.cmbReport.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Controls.Add(this.cmbReport);

            this.btnSave.Text = "Сохранить в файл..."; this.btnSave.Location = new Point(520, 11);
            this.btnSave.Size = new Size(140, 27);
            this.Controls.Add(this.btnSave);

            this.txtReport.Multiline = true; this.txtReport.ReadOnly = true;
            this.txtReport.ScrollBars = ScrollBars.Both; this.txtReport.WordWrap = false;
            this.txtReport.Font = new Font("Consolas", 10F);
            this.txtReport.Location = new Point(15, 48); this.txtReport.Size = new Size(645, 475);
            this.Controls.Add(this.txtReport);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    #endregion

    private ComboBox cmbReport = new ComboBox();
    private TextBox txtReport = new TextBox();
    private Button btnSave = new Button();
}
