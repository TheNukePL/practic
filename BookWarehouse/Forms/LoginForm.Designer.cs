namespace BookWarehouse.Forms;

partial class LoginForm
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
            this.Text = "Вход — Складской учёт книг";
            this.ClientSize = new Size(400, 250);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.MaximizeBox = false;

            this.lblLogin.Text = "Логин:";
            this.lblLogin.Location = new Point(30, 30);
            this.lblLogin.Size = new Size(100, 22);

            this.txtLogin.Location = new Point(140, 27);
            this.txtLogin.Size = new Size(220, 24);

            this.lblPassword.Text = "Пароль:";
            this.lblPassword.Location = new Point(30, 70);
            this.lblPassword.Size = new Size(100, 22);

            this.txtPassword.Location = new Point(140, 67);
            this.txtPassword.Size = new Size(220, 24);
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnLogin.Text = "Войти";
            this.btnLogin.Location = new Point(140, 110);
            this.btnLogin.Size = new Size(220, 32);

            this.lblError.Location = new Point(30, 155);
            this.lblError.Size = new Size(340, 40);
            this.lblError.ForeColor = Color.Red;

            this.lblDb.Text = "БД: ...";
            this.lblDb.Location = new Point(30, 205);
            this.lblDb.Size = new Size(340, 22);

            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblDb);
            this.Load += LoginForm_Load;
            this.btnLogin.Click += btnLogin_Click;
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    #endregion

    private Label lblLogin = new Label();
    private TextBox txtLogin = new TextBox();
    private Label lblPassword = new Label();
    private TextBox txtPassword = new TextBox();
    private Label lblError = new Label();
    private Button btnLogin = new Button();
    private Label lblDb = new Label();
}
