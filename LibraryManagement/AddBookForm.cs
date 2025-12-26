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
    public partial class AddBookForm : Form
    {
        public AddBookForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtISBN.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            LibraryContext context = new LibraryContext();

            Book book = new Book
            {
                Title = txtTitle.Text,
                Author = txtAuthor.Text,
                Category = txtCategory.Text,
                ISBN = txtISBN.Text,
                TotalQuantity = int.Parse(txtTotalQuantity.Text),
                AvailableQuantity = int.Parse(txtAvailableQuantity.Text),
                CreatedDate = DateTime.Now
            };

            context.Books.Add(book);
            context.SaveChanges();

            MessageBox.Show("Book added successfully!");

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
            txtTitle.Clear();
            txtAuthor.Clear();
            txtCategory.Clear();
            txtISBN.Clear();
            txtTotalQuantity.Clear();
            txtAvailableQuantity.Clear();
        }
    }
}
