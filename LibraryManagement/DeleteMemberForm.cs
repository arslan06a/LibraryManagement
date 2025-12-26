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
    public partial class DeleteMemberForm : Form
    {
        LibraryContext context = new LibraryContext();
        public DeleteMemberForm()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMemberId.Text, out int id))
            {
                MessageBox.Show("Enter a valid Member ID.");
                return;
            }

            Member member = context.Members.Find(id);

            if (member == null)
            {
                MessageBox.Show("Member not found.");
                return;
            }

            // Confirm before delete
            DialogResult dr = MessageBox.Show(
                $"Are you sure you want to delete '{member.Name}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                context.Members.Remove(member);
                context.SaveChanges();
                MessageBox.Show("Member deleted successfully.");
                txtMemberId.Clear();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtMemberId.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
