namespace LibraryManagement
{
    partial class AddMemberForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddMemberForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtName = new TextBox();
            txtRegNo = new TextBox();
            txtDepartment = new TextBox();
            txtContact = new TextBox();
            txtEmail = new TextBox();
            btnAdd = new Button();
            btnClear = new Button();
            btnClose = new Button();
            label6 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = Color.Coral;
            label1.Location = new Point(78, 125);
            label1.Name = "label1";
            label1.Size = new Size(50, 18);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label2.ForeColor = Color.Coral;
            label2.Location = new Point(78, 168);
            label2.Name = "label2";
            label2.Size = new Size(121, 18);
            label2.TabIndex = 1;
            label2.Text = "Registration No";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label3.ForeColor = Color.Coral;
            label3.Location = new Point(78, 212);
            label3.Name = "label3";
            label3.Size = new Size(95, 18);
            label3.TabIndex = 2;
            label3.Text = "Department";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label4.ForeColor = Color.Coral;
            label4.Location = new Point(78, 267);
            label4.Name = "label4";
            label4.Size = new Size(66, 18);
            label4.TabIndex = 3;
            label4.Text = "Contact";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Coral;
            label5.Location = new Point(78, 329);
            label5.Name = "label5";
            label5.Size = new Size(47, 18);
            label5.TabIndex = 4;
            label5.Text = "Email";
            // 
            // txtName
            // 
            txtName.Location = new Point(216, 121);
            txtName.Name = "txtName";
            txtName.Size = new Size(171, 23);
            txtName.TabIndex = 5;
            // 
            // txtRegNo
            // 
            txtRegNo.Location = new Point(216, 165);
            txtRegNo.Name = "txtRegNo";
            txtRegNo.Size = new Size(171, 23);
            txtRegNo.TabIndex = 6;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(216, 206);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(171, 23);
            txtDepartment.TabIndex = 7;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(216, 261);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(171, 23);
            txtContact.TabIndex = 8;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(216, 323);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(171, 23);
            txtEmail.TabIndex = 9;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnAdd.ForeColor = Color.Coral;
            btnAdd.Location = new Point(544, 152);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 23);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add Member";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClear.ForeColor = Color.Coral;
            btnClear.Location = new Point(544, 225);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnClose
            // 
            btnClose.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClose.ForeColor = Color.Coral;
            btnClose.Location = new Point(544, 300);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 12;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.WhiteSmoke;
            label6.Font = new Font("Arial Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Coral;
            label6.Location = new Point(264, 18);
            label6.Name = "label6";
            label6.Size = new Size(180, 33);
            label6.TabIndex = 17;
            label6.Text = "Add Member";
            // 
            // AddMemberForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnAdd);
            Controls.Add(txtEmail);
            Controls.Add(txtContact);
            Controls.Add(txtDepartment);
            Controls.Add(txtRegNo);
            Controls.Add(txtName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddMemberForm";
            Text = "AddMemberForm";
            Load += AddMemberForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtName;
        private TextBox txtRegNo;
        private TextBox txtDepartment;
        private TextBox txtContact;
        private TextBox txtEmail;
        private Button btnAdd;
        private Button btnClear;
        private Button btnClose;
        private Label label6;
    }
}