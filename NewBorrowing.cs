using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HovLibrary
{
    public partial class NewBorrowing : Form
    {
        public NewBorrowing()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void NewBorrowing_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hovLibraryDataSet.Language' table. You can move, or remove it, as needed.
            this.languageTableAdapter.Fill(this.hovLibraryDataSet.Language);
            // TODO: This line of code loads data into the 'hovLibraryDataSet.Publisher' table. You can move, or remove it, as needed.
            this.publisherTableAdapter.Fill(this.hovLibraryDataSet.Publisher);
            // TODO: This line of code loads data into the 'hovLibraryDataSet.Borrowing' table. You can move, or remove it, as needed.
            this.borrowingTableAdapter.Fill(this.hovLibraryDataSet.Borrowing);

        }
    }
}
