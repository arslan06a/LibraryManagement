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
    public partial class ViewBooksForm : Form
    {
        LibraryContext context = new LibraryContext();
        public ViewBooksForm()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void ViewBooksForm_Load(object sender, EventArgs e)
        {

        }
        private void LoadBooks()
        {
            dgvBooks.DataSource = context.Books
                .Select(b => new
                {
                    b.BookId,
                    b.Title,
                    b.Author,
                    b.Category,
                    b.ISBN,
                    b.TotalQuantity,
                    b.AvailableQuantity,
                    b.CreatedDate
                })
                .ToList();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadBooks();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
