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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ManageBooksForm booksForm = new ManageBooksForm();
            booksForm.ShowDialog();
        }

        private void btnMembers_Click(object sender, EventArgs e)
        {
            ManageMembersForm membersForm = new ManageMembersForm();
            membersForm.ShowDialog();
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            IssueBookForm issueForm = new IssueBookForm();
            issueForm.ShowDialog();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            ReturnBookForm returnForm = new ReturnBookForm();
            returnForm.ShowDialog();
        }

        private void btnIssued_Click(object sender, EventArgs e)
        {
            IssuedBookForm issuedForm = new IssuedBookForm();
            issuedForm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 login= new Form1();
            login.Show();
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
