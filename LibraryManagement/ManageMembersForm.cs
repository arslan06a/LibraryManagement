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
    public partial class ManageMembersForm : Form
    {
        public ManageMembersForm()
        {
            InitializeComponent();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            AddMemberForm addMember = new AddMemberForm();
            addMember.ShowDialog();
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            UpdateMemberForm updateMember = new UpdateMemberForm();
            updateMember.ShowDialog();
        }

        private void btnDeleteMember_Click(object sender, EventArgs e)
        {
            DeleteMemberForm deleteMember = new DeleteMemberForm();
            deleteMember.ShowDialog();
        }

        private void btnSearchMember_Click(object sender, EventArgs e)
        {
            SearchMemberForm searchMember = new SearchMemberForm();
            searchMember.ShowDialog();
        }

        private void btnViewMember_Click(object sender, EventArgs e)
        {
            ViewMembersForm viewMembers = new ViewMembersForm();
            viewMembers.ShowDialog();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
