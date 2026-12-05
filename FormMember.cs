using System;
using System.Data;
using System.Windows.Forms;

namespace HovLibrary
{
    public partial class FormMember : Form
    {
        int memberId = 0;

        public FormMember()
        {
            InitializeComponent();
        }

        private void FormMember_Load(object sender, EventArgs e)
        {
            this.memberTableAdapter.Fill(this.hovLibraryDataSet.Member);

            comboBox1.Items.Clear();
            comboBox1.Items.Add("Male");
            comboBox1.Items.Add("Female");

            SetEdit(false);
        }

        private void SetEdit(bool status)
        {
            textBox1.ReadOnly = !status;
            textBox2.ReadOnly = !status;
            textBox3.ReadOnly = !status;
            textBox4.ReadOnly = !status;
            textBox5.ReadOnly = !status;

            dateTimePicker1.Enabled = status;
            comboBox1.Enabled = status;

            button1.Enabled = !status;

            // Aktifkan jika kamu sudah punya button2
            // button2.Enabled = status;
        }

        private void dataGridView1_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataRowView row =
                dataGridView1.Rows[e.RowIndex].DataBoundItem as DataRowView;

            if (row == null)
                return;

            memberId = Convert.ToInt32(row["id"]);

            textBox1.Text = row["name"].ToString();
            textBox2.Text = row["phone_number"].ToString();
            textBox3.Text = row["email"].ToString();
            textBox4.Text = row["city_of_birth"].ToString();
            textBox5.Text = row["address"].ToString();
            comboBox1.Text = row["gender"].ToString();

            if (row["date_of_birth"] != DBNull.Value)
            {
                dateTimePicker1.Value =
                    Convert.ToDateTime(row["date_of_birth"]);
            }

            SetEdit(false);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (memberId == 0)
            {
                MessageBox.Show("Pilih member terlebih dahulu.");
                return;
            }

            SetEdit(true);
        }

        // =========================================
        // EVENT LAMA
        // Jangan dihapus karena masih digunakan
        // oleh FormMember.Designer.cs
        // =========================================

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(
            object sender,
            EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {

        }
    }
}