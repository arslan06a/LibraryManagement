namespace LibraryManagement
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            label1 = new Label();
            btnBooks = new Button();
            btnMembers = new Button();
            btnIssue = new Button();
            btnReturn = new Button();
            label2 = new Label();
            btnIssued = new Button();
            btnLogout = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.DarkSalmon;
            label1.Font = new Font("Arial Black", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(70, 32);
            label1.Name = "label1";
            label1.Size = new Size(639, 38);
            label1.TabIndex = 0;
            label1.Text = "Welcome To Library Management System!";
            // 
            // btnBooks
            // 
            btnBooks.BackColor = Color.DarkSalmon;
            btnBooks.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnBooks.ForeColor = Color.Transparent;
            btnBooks.Location = new Point(45, 233);
            btnBooks.Name = "btnBooks";
            btnBooks.Size = new Size(156, 31);
            btnBooks.TabIndex = 1;
            btnBooks.Text = "Manage Books";
            btnBooks.UseVisualStyleBackColor = false;
            btnBooks.Click += button1_Click;
            // 
            // btnMembers
            // 
            btnMembers.BackColor = Color.DarkSalmon;
            btnMembers.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnMembers.ForeColor = Color.Transparent;
            btnMembers.Location = new Point(310, 233);
            btnMembers.Name = "btnMembers";
            btnMembers.Size = new Size(156, 31);
            btnMembers.TabIndex = 2;
            btnMembers.Text = "Manage Members";
            btnMembers.UseVisualStyleBackColor = false;
            btnMembers.Click += btnMembers_Click;
            // 
            // btnIssue
            // 
            btnIssue.BackColor = Color.DarkSalmon;
            btnIssue.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnIssue.ForeColor = Color.Transparent;
            btnIssue.Location = new Point(579, 233);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(156, 31);
            btnIssue.TabIndex = 3;
            btnIssue.Text = "Issue Book";
            btnIssue.UseVisualStyleBackColor = false;
            btnIssue.Click += btnIssue_Click;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.DarkSalmon;
            btnReturn.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnReturn.ForeColor = Color.Transparent;
            btnReturn.Location = new Point(45, 318);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(156, 31);
            btnReturn.TabIndex = 4;
            btnReturn.Text = "Return Book";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.DarkSalmon;
            label2.Font = new Font("Arial Black", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(45, 158);
            label2.Name = "label2";
            label2.Size = new Size(448, 30);
            label2.TabIndex = 5;
            label2.Text = "Select the action you want to perform";
            // 
            // btnIssued
            // 
            btnIssued.BackColor = Color.DarkSalmon;
            btnIssued.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnIssued.ForeColor = Color.Transparent;
            btnIssued.Location = new Point(310, 318);
            btnIssued.Name = "btnIssued";
            btnIssued.Size = new Size(156, 31);
            btnIssued.TabIndex = 7;
            btnIssued.Text = "View Issued Books";
            btnIssued.UseVisualStyleBackColor = false;
            btnIssued.Click += btnIssued_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.DarkSalmon;
            btnLogout.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnLogout.ForeColor = Color.Transparent;
            btnLogout.Location = new Point(579, 318);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(156, 31);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.DarkSalmon;
            btnExit.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnExit.ForeColor = Color.Transparent;
            btnExit.Location = new Point(310, 394);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(156, 31);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PeachPuff;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnIssued);
            Controls.Add(btnLogout);
            Controls.Add(label2);
            Controls.Add(btnReturn);
            Controls.Add(btnIssue);
            Controls.Add(btnMembers);
            Controls.Add(btnBooks);
            Controls.Add(label1);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnBooks;
        private Button btnMembers;
        private Button btnIssue;
        private Button btnReturn;
        private Label label2;
        private Button btnIssued;
        private Button btnLogout;
        private Button btnExit;
    }
}