using System;
using System.Windows.Forms;

namespace HovLibrary
{
    public partial class HovLibrary : Form
    {
        public HovLibrary()
        {
            InitializeComponent();

            // Main Form harus menjadi MDI
            IsMdiContainer = true;

            // Main Form langsung Maximized
            WindowState = FormWindowState.Maximized;
        }

        private void masterToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void borowingToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void logOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult hasil = MessageBox.Show(
                "Apakah Anda yakin ingin logout?",
                "Konfirmasi Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (hasil == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void memberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Cek apakah Form Member sudah terbuka
            foreach (FormMember form in this.MdiChildren)
            {
                if (form is FormMember)
                {
                    form.Activate();
                    return;
                }
            }

            // Kalau belum terbuka, buat Form Member
            FormMember member = new FormMember();

            member.MdiParent = this;

            member.StartPosition =
                FormStartPosition.CenterScreen;

            member.Show();
        }

        private void bookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Cek apakah Form Master Book sudah terbuka
            foreach (Form form in this.MdiChildren)
            {
                if (form is FormMasterBook)
                {
                    form.Activate();
                    return;
                }
            }

            // Kalau belum terbuka, buat Form Master Book
            FormMasterBook book = new FormMasterBook();

            book.MdiParent = this;

            book.StartPosition =
                FormStartPosition.CenterScreen;

            book.Show();
        }

        private void HovLibrary_Load(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
}