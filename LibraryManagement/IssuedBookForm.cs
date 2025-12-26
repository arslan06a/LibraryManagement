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
    public partial class IssuedBookForm : Form
    {
        LibraryContext context = new LibraryContext();
        public IssuedBookForm()
        {
            InitializeComponent();
            LoadIssuedBooks();
        }
        private void LoadIssuedBooks()
        {
            dgvIssuedBooks.DataSource = context.IssuedBooks
                .Select(i => new
                {
                    i.IssueId,
                    BookTitle = i.Book.Title,
                    MemberName = i.Member.Name,
                    i.IssueDate,
                    i.DueDate,
                    i.ReturnDate,
                    i.Status
                })
                .ToList();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadIssuedBooks();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
