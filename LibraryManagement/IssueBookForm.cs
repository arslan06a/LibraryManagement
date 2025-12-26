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
    public partial class IssueBookForm : Form
    {
        LibraryContext context = new LibraryContext();
        public IssueBookForm()
        {
            InitializeComponent();
            dtpIssueDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(14); // default 2 weeks
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookId.Text, out int bookId) ||
                !int.TryParse(txtMemberId.Text, out int memberId))
            {
                MessageBox.Show("Enter valid Book ID and Member ID");
                return;
            }

            // Check if book exists
            Book book = context.Books.Find(bookId);
            if (book == null)
            {
                MessageBox.Show("Book not found");
                return;
            }

            // Check if member exists
            Member member = context.Members.Find(memberId);
            if (member == null)
            {
                MessageBox.Show("Member not found");
                return;
            }

            // Check if book is available
            if (book.AvailableQuantity <= 0)
            {
                MessageBox.Show("No copies available to issue");
                return;
            }

            IssuedBook issuedBook = new IssuedBook
            {
                BookId = bookId,
                MemberId = memberId,
                IssueDate = dtpIssueDate.Value,
                DueDate = dtpDueDate.Value,
                ReturnDate = null,
                Status = "Issued"
            };

            context.IssuedBooks.Add(issuedBook);

            // Reduce available quantity
            book.AvailableQuantity -= 1;

            context.SaveChanges();
            MessageBox.Show("Book issued successfully!");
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
            txtMemberId.Clear();
            dtpIssueDate.Value = DateTime.Now;
            dtpDueDate.Value = DateTime.Now.AddDays(14);
        }
    }
}
