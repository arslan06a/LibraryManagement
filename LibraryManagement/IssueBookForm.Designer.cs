namespace LibraryManagement
{
    partial class IssueBookForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IssueBookForm));
            txtBookId = new TextBox();
            txtMemberId = new TextBox();
            dtpIssueDate = new DateTimePicker();
            dtpDueDate = new DateTimePicker();
            btnIssue = new Button();
            btnClear = new Button();
            btnClose = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(228, 103);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(156, 23);
            txtBookId.TabIndex = 0;
            // 
            // txtMemberId
            // 
            txtMemberId.Location = new Point(228, 161);
            txtMemberId.Name = "txtMemberId";
            txtMemberId.Size = new Size(156, 23);
            txtMemberId.TabIndex = 1;
            // 
            // dtpIssueDate
            // 
            dtpIssueDate.Location = new Point(228, 227);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(200, 23);
            dtpIssueDate.TabIndex = 2;
            // 
            // dtpDueDate
            // 
            dtpDueDate.Location = new Point(228, 305);
            dtpDueDate.Name = "dtpDueDate";
            dtpDueDate.Size = new Size(200, 23);
            dtpDueDate.TabIndex = 3;
            // 
            // btnIssue
            // 
            btnIssue.BackColor = Color.WhiteSmoke;
            btnIssue.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnIssue.ForeColor = Color.IndianRed;
            btnIssue.Location = new Point(111, 403);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(75, 35);
            btnIssue.TabIndex = 4;
            btnIssue.Text = "Issue Book";
            btnIssue.UseVisualStyleBackColor = false;
            btnIssue.Click += btnIssue_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.WhiteSmoke;
            btnClear.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnClear.ForeColor = Color.IndianRed;
            btnClear.Location = new Point(309, 403);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 35);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.WhiteSmoke;
            btnClose.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnClose.ForeColor = Color.IndianRed;
            btnClose.Location = new Point(490, 403);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 35);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.WhiteSmoke;
            label1.Font = new Font("Arial Black", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.IndianRed;
            label1.Location = new Point(288, 9);
            label1.Name = "label1";
            label1.Size = new Size(182, 38);
            label1.TabIndex = 17;
            label1.Text = "Issue Book";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.WhiteSmoke;
            label2.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.IndianRed;
            label2.Location = new Point(73, 101);
            label2.Name = "label2";
            label2.Size = new Size(75, 22);
            label2.TabIndex = 18;
            label2.Text = "Book ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.WhiteSmoke;
            label3.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.IndianRed;
            label3.Location = new Point(73, 159);
            label3.Name = "label3";
            label3.Size = new Size(99, 22);
            label3.TabIndex = 19;
            label3.Text = "Member ID";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.WhiteSmoke;
            label4.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.IndianRed;
            label4.Location = new Point(73, 228);
            label4.Name = "label4";
            label4.Size = new Size(98, 22);
            label4.TabIndex = 20;
            label4.Text = "Issue Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.WhiteSmoke;
            label5.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.IndianRed;
            label5.Location = new Point(73, 305);
            label5.Name = "label5";
            label5.Size = new Size(86, 22);
            label5.TabIndex = 21;
            label5.Text = "Due Date";
            // 
            // IssueBookForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnIssue);
            Controls.Add(dtpDueDate);
            Controls.Add(dtpIssueDate);
            Controls.Add(txtMemberId);
            Controls.Add(txtBookId);
            Name = "IssueBookForm";
            Text = "IssueBookForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtBookId;
        private TextBox txtMemberId;
        private DateTimePicker dtpIssueDate;
        private DateTimePicker dtpDueDate;
        private Button btnIssue;
        private Button btnClear;
        private Button btnClose;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
    }
}