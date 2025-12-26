using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagement
{
    public partial class SearchBookForm : Form
    {
        LibraryContext context = new LibraryContext();
        public SearchBookForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter a keyword.");
                return;
            }

            var results = context.Books
                .Where(b => b.Title.Contains(keyword) ||
                            b.Author.Contains(keyword) ||
                            b.Category.Contains(keyword))
                .ToList();

            if (results.Count == 0)
            {
                MessageBox.Show("No matching books found.");
            }

            dgvBooks.DataSource = results;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
