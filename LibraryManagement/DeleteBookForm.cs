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
    public partial class DeleteBookForm : Form
    {
        LibraryContext context = new LibraryContext();
        public DeleteBookForm()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookId.Text, out int id))
            {
                MessageBox.Show("Enter a valid Book ID.");
                return;
            }

            Book book = context.Books.Find(id);

            if (book == null)
            {
                MessageBox.Show("Book not found.");
                return;
            }

            // Optional: confirm before delete
            DialogResult dr = MessageBox.Show(
                $"Are you sure you want to delete '{book.Title}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                context.Books.Remove(book);
                context.SaveChanges();
                MessageBox.Show("Book deleted successfully.");
                txtBookId.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtBookId.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
