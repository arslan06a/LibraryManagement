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
    public partial class UpdateBookForm : Form
    {
        public UpdateBookForm()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookId.Text, out int id))
            {
                MessageBox.Show("Enter a valid Book ID.");
                return;
            }
            LibraryContext context = new LibraryContext();

            Book book = context.Books.Find(id);

            if (book == null)
            {
                MessageBox.Show("Book not found.");
                return;
            }

            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            txtCategory.Text = book.Category;
            txtISBN.Text = book.ISBN;
            txtTotalQuantity.Text = book.TotalQuantity.ToString();
            txtAvailableQuantity.Text = book.AvailableQuantity.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            LibraryContext context = new LibraryContext();

            int id = int.Parse(txtBookId.Text);
            Book book = context.Books.Find(id);

            if (book == null)
            {
                MessageBox.Show("Book not found.");
                return;
            }

            book.Title = txtTitle.Text;
            book.Author = txtAuthor.Text;
            book.Category = txtCategory.Text;
            book.ISBN = txtISBN.Text;
            book.TotalQuantity = int.Parse(txtTotalQuantity.Text);
            book.AvailableQuantity = int.Parse(txtAvailableQuantity.Text);

            // CreatedDate is NOT changed
            context.SaveChanges();

            MessageBox.Show("Book updated successfully.");
            ClearFields();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ClearFields()
        {
            txtBookId.Clear();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtISBN.Clear();
            txtTotalQuantity.Clear();
            txtAvailableQuantity.Clear();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
