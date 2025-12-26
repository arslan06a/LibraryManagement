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
    public partial class ManageBooksForm : Form
    {
        public ManageBooksForm()
        {
            InitializeComponent();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            AddBookForm addBook = new AddBookForm();
            addBook.ShowDialog();
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            UpdateBookForm updateBook = new UpdateBookForm();
            updateBook.ShowDialog();
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            DeleteBookForm deleteBook = new DeleteBookForm();
            deleteBook.ShowDialog();
        }

        private void btnSearchBook_Click(object sender, EventArgs e)
        {
            SearchBookForm searchBook = new SearchBookForm();
            searchBook.ShowDialog();
        }

        private void ManageBooksForm_Load(object sender, EventArgs e)
        {

        }

        private void btnViewBooks_Click(object sender, EventArgs e)
        {
            ViewBooksForm viewBooks = new ViewBooksForm();
            viewBooks.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
