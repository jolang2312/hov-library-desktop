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
    public partial class BookLiist : Form
    {
        public BookLiist()
        {
            InitializeComponent();
        }

        private void BookLiist_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'hovLibraryDataSet.BookDetails' table. You can move, or remove it, as needed.
            this.bookDetailsTableAdapter.Fill(this.hovLibraryDataSet.BookDetails);

        }
    }
}
