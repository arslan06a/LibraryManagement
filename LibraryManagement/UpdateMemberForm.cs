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
    public partial class UpdateMemberForm : Form
    {
        public UpdateMemberForm()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMemberId.Text, out int id))
            {
                MessageBox.Show("Enter a valid Member ID.");
                return;
            }

            LibraryContext context = new LibraryContext();
            Member member = context.Members.Find(id);

            if (member == null)
            {
                MessageBox.Show("Member not found.");
                return;
            }

            txtName.Text = member.Name;
            txtRegNo.Text = member.RegistrationNo;
            txtDepartment.Text = member.Department;
            txtContact.Text = member.Contact;
            txtEmail.Text = member.Email;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            LibraryContext context = new LibraryContext();

            int id = int.Parse(txtMemberId.Text);
            Member member = context.Members.Find(id);

            if (member == null)
            {
                MessageBox.Show("Member not found.");
                return;
            }

            member.Name = txtName.Text;
            member.RegistrationNo = txtRegNo.Text;
            member.Department = txtDepartment.Text;
            member.Contact = txtContact.Text;
            member.Email = txtEmail.Text;

            context.SaveChanges();

            MessageBox.Show("Member updated successfully!");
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
            txtMemberId.Clear();
            txtName.Clear();
            txtRegNo.Clear();
            txtDepartment.Clear();
            txtContact.Clear();
            txtEmail.Clear();
        }
    }
}
