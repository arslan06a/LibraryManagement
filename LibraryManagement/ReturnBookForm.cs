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
    public partial class ReturnBookForm : Form
    {
        LibraryContext context = new LibraryContext();
        public ReturnBookForm()
        {
            InitializeComponent();
            LoadIssuedBooks();
        }
        private void LoadIssuedBooks()
        {
            dgvIssuedBooks.DataSource = context.IssuedBooks
                .Where(i => i.Status == "Issued")
                .Select(i => new
                {
                    i.IssueId,
                    BookTitle = i.Book.Title,
                    MemberName = i.Member.Name,
                    i.IssueDate,
                    i.DueDate
                })
                .ToList();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvIssuedBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to return");
                return;
            }

            int issueId = (int)dgvIssuedBooks.SelectedRows[0]
                            .Cells["IssueId"].Value;

            IssuedBook issuedBook = context.IssuedBooks.Find(issueId);

            if (issuedBook == null) return;

            // Update issue record
            issuedBook.Status = "Returned";
            issuedBook.ReturnDate = DateTime.Now;

            // Update book availability
            Book book = context.Books.Find(issuedBook.BookId);
            if (book != null)
            {
                book.AvailableQuantity += 1;
            }

            context.SaveChanges();
            MessageBox.Show("Book returned successfully");

            // Refresh grid → row disappears
            LoadIssuedBooks();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
