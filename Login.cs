using System;
using System.Windows.Forms;

namespace es_dnevnik_jovan_jovanovic
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtEmail.Text.Trim() == "jovan@gmail.com" && txtLozinka.Text == "12345")
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Pogresan e-mail ili lozinka.", "Login");
                txtLozinka.Clear();
                txtLozinka.Focus();
            }
        }
    }
}
