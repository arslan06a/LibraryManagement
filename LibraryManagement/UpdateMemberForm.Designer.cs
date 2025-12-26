namespace LibraryManagement
{
    partial class UpdateMemberForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateMemberForm));
            label6 = new Label();
            btnClose = new Button();
            btnClear = new Button();
            btnUpdate = new Button();
            txtEmail = new TextBox();
            txtContact = new TextBox();
            txtDepartment = new TextBox();
            txtRegNo = new TextBox();
            txtName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtMemberId = new TextBox();
            label7 = new Label();
            btnLoad = new Button();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Black", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Chocolate;
            label6.Location = new Point(270, 19);
            label6.Name = "label6";
            label6.Size = new Size(250, 38);
            label6.TabIndex = 31;
            label6.Text = "Update Member";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Peru;
            btnClose.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClose.ForeColor = Color.Transparent;
            btnClose.Location = new Point(654, 308);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 30);
            btnClose.TabIndex = 30;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Peru;
            btnClear.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClear.ForeColor = Color.Transparent;
            btnClear.Location = new Point(500, 308);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 30);
            btnClear.TabIndex = 29;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Peru;
            btnUpdate.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnUpdate.ForeColor = Color.Transparent;
            btnUpdate.Location = new Point(654, 225);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 30);
            btnUpdate.TabIndex = 28;
            btnUpdate.Text = "Update Member";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(208, 350);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(182, 23);
            txtEmail.TabIndex = 27;
            // 
            // txtContact
            // 
            txtContact.Location = new Point(208, 288);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(182, 23);
            txtContact.TabIndex = 26;
            // 
            // txtDepartment
            // 
            txtDepartment.Location = new Point(208, 233);
            txtDepartment.Name = "txtDepartment";
            txtDepartment.Size = new Size(182, 23);
            txtDepartment.TabIndex = 25;
            // 
            // txtRegNo
            // 
            txtRegNo.Location = new Point(208, 192);
            txtRegNo.Name = "txtRegNo";
            txtRegNo.Size = new Size(182, 23);
            txtRegNo.TabIndex = 24;
            // 
            // txtName
            // 
            txtName.Location = new Point(208, 148);
            txtName.Name = "txtName";
            txtName.Size = new Size(182, 23);
            txtName.TabIndex = 23;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label5.ForeColor = Color.Chocolate;
            label5.Location = new Point(77, 357);
            label5.Name = "label5";
            label5.Size = new Size(47, 18);
            label5.TabIndex = 22;
            label5.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label4.ForeColor = Color.Chocolate;
            label4.Location = new Point(77, 295);
            label4.Name = "label4";
            label4.Size = new Size(66, 18);
            label4.TabIndex = 21;
            label4.Text = "Contact";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label3.ForeColor = Color.Chocolate;
            label3.Location = new Point(77, 240);
            label3.Name = "label3";
            label3.Size = new Size(95, 18);
            label3.TabIndex = 20;
            label3.Text = "Department";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label2.ForeColor = Color.Chocolate;
            label2.Location = new Point(77, 199);
            label2.Name = "label2";
            label2.Size = new Size(121, 18);
            label2.TabIndex = 19;
            label2.Text = "Registration No";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = Color.Chocolate;
            label1.Location = new Point(77, 153);
            label1.Name = "label1";
            label1.Size = new Size(50, 18);
            label1.TabIndex = 18;
            label1.Text = "Name";
            // 
            // txtMemberId
            // 
            txtMemberId.Location = new Point(208, 103);
            txtMemberId.Name = "txtMemberId";
            txtMemberId.Size = new Size(182, 23);
            txtMemberId.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label7.ForeColor = Color.Chocolate;
            label7.Location = new Point(77, 108);
            label7.Name = "label7";
            label7.Size = new Size(85, 18);
            label7.TabIndex = 32;
            label7.Text = "Member ID";
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.Peru;
            btnLoad.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnLoad.ForeColor = Color.Transparent;
            btnLoad.Location = new Point(500, 225);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 30);
            btnLoad.TabIndex = 35;
            btnLoad.Text = "Load Member";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // UpdateMemberForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoad);
            Controls.Add(txtMemberId);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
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
            Name = "UpdateMemberForm";
            Text = "UpdateMemberForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        private Button btnClose;
        private Button btnClear;
        private Button btnUpdate;
        private TextBox txtEmail;
        private TextBox txtContact;
        private TextBox txtDepartment;
        private TextBox txtRegNo;
        private TextBox txtName;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtMemberId;
        private Label label7;
        private Button btnLoad;
    }
}