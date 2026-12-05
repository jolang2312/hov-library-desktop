using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HovLibrary
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(
                    Encoding.UTF8.GetBytes(password)
                );

                StringBuilder hasil = new StringBuilder();

                foreach (byte b in bytes)
                {
                    hasil.Append(b.ToString("x2"));
                }

                return hasil.ToString();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = textBox1.Text.Trim();
            string password = textBox3.Text;

            // Validasi input
            if (email == "" || password == "")
            {
                MessageBox.Show(
                    "Email dan password tidak boleh kosong!",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            // Ubah password input menjadi SHA256
            string passwordHash = HashPassword(password);

            try
            {
                using (HovLibraryEntities db = new HovLibraryEntities())
                {
                    Employee employee = db.Employees
                        .FirstOrDefault(x =>
                            x.email == email &&
                            x.password == passwordHash &&
                            x.deleted_at == null
                        );

                    if (employee != null)
                    {
                        MessageBox.Show(
                            "Login berhasil!",
                            "Informasi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        this.Hide();

                        HovLibrary mainForm = new HovLibrary();
                        mainForm.ShowDialog();

                        this.Show();

                        // Kosongkan password setelah kembali dari Main Form
                        textBox3.Clear();
                        textBox3.Focus();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Email atau password salah!",
                            "Login Gagal",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );

                        textBox3.Clear();
                        textBox3.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Terjadi kesalahan:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            // Password disembunyikan
            textBox3.UseSystemPasswordChar = true;

            // Fokus pertama ke Email
            textBox1.Focus();
        }
    }
}