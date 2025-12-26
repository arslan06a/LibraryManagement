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
    public partial class AddMemberForm : Form
    {
        public AddMemberForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Basic validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required.");
                return;
            }

            LibraryContext context = new LibraryContext();

            Member member = new Member
            {
                Name = txtName.Text,
                RegistrationNo = txtRegNo.Text,
                Department = txtDepartment.Text,
                Contact = txtContact.Text,
                Email = txtEmail.Text,
                JoinDate = DateTime.Now, // set automatically
                // Status removed
            };

            context.Members.Add(member);
            context.SaveChanges();

            MessageBox.Show("Member added successfully!");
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
            txtName.Clear();
            txtRegNo.Clear();
            txtDepartment.Clear();
            txtContact.Clear();
            txtEmail.Clear();
        }

        private void AddMemberForm_Load(object sender, EventArgs e)
        {

        }
    }
}
