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
    public partial class SearchMemberForm : Form
    {
        LibraryContext context = new LibraryContext();
        public SearchMemberForm()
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

            var results = context.Members
                .Where(m => m.Name.Contains(keyword) ||
                            m.RegistrationNo.Contains(keyword) ||
                            m.Department.Contains(keyword) ||
                            m.Contact.Contains(keyword) ||
                            m.Email.Contains(keyword))
                .ToList();

            if (results.Count == 0)
            {
                MessageBox.Show("No matching members found.");
            }

            dgvMembers.DataSource = results;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
