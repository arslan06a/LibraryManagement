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
    public partial class ViewMembersForm : Form
    {
        LibraryContext context = new LibraryContext();
        public ViewMembersForm()
        {
            InitializeComponent();
            LoadMembers();
        }
        private void LoadMembers()
        {
            dgvMembers.DataSource = context.Members
                .Select(m => new
                {
                    m.MemberId,
                    m.Name,
                    m.RegistrationNo,
                    m.Department,
                    m.Contact,
                    m.Email,
                    m.JoinDate,
                    m.Status
                })
                .ToList();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadMembers();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
