using System.Drawing;
using System.Windows.Forms;

namespace SistemaPapelaria.View
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitulo;
        private Label lblLogin;
        private Label lblSenha;
        private TextBox txtLogin;
        private TextBox txtSenha;
        private Button btnEntrar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label
            {
                Text = "Sistema Papelaria - Login",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(55, 20),
                AutoSize = true
            };

            lblLogin = new Label
            {
                Text = "Login:",
                Location = new Point(40, 70),
                AutoSize = true
            };

            txtLogin = new TextBox
            {
                Name = "txtLogin",
                Location = new Point(40, 90),
                Width = 240
            };

            lblSenha = new Label
            {
                Text = "Senha:",
                Location = new Point(40, 130),
                AutoSize = true
            };

            txtSenha = new TextBox
            {
                Name = "txtSenha",
                Location = new Point(40, 150),
                Width = 240,
                UseSystemPasswordChar = true
            };

            btnEntrar = new Button
            {
                Name = "btnEntrar",
                Text = "Entrar",
                Location = new Point(40, 195),
                Width = 240,
                Height = 35,
                BackColor = Color.SteelBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            ClientSize = new Size(320, 260);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Text = "Acesso ao Sistema";
            Controls.AddRange(new Control[] { lblTitulo, lblLogin, txtLogin, lblSenha, txtSenha, btnEntrar });
        }
    }
}