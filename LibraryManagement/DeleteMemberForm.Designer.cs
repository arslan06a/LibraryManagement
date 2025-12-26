namespace LibraryManagement
{
    partial class DeleteMemberForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeleteMemberForm));
            label7 = new Label();
            btnClose = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            label8 = new Label();
            txtMemberId = new TextBox();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.RoyalBlue;
            label7.Font = new Font("Arial Black", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Transparent;
            label7.Location = new Point(225, 51);
            label7.Name = "label7";
            label7.Size = new Size(240, 38);
            label7.TabIndex = 45;
            label7.Text = "Delete Member";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.RoyalBlue;
            btnClose.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClose.ForeColor = Color.Transparent;
            btnClose.Location = new Point(516, 293);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 29);
            btnClose.TabIndex = 44;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.RoyalBlue;
            btnClear.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClear.ForeColor = Color.Transparent;
            btnClear.Location = new Point(330, 293);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 29);
            btnClear.TabIndex = 43;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.RoyalBlue;
            btnDelete.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnDelete.ForeColor = Color.Transparent;
            btnDelete.Location = new Point(133, 293);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 29);
            btnDelete.TabIndex = 42;
            btnDelete.Text = "Delete Book";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.RoyalBlue;
            label8.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Transparent;
            label8.Location = new Point(136, 164);
            label8.Name = "label8";
            label8.Size = new Size(99, 22);
            label8.TabIndex = 41;
            label8.Text = "Member ID";
            // 
            // txtMemberId
            // 
            txtMemberId.Location = new Point(278, 161);
            txtMemberId.Name = "txtMemberId";
            txtMemberId.Size = new Size(187, 23);
            txtMemberId.TabIndex = 40;
            // 
            // DeleteMemberForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(label8);
            Controls.Add(txtMemberId);
            Name = "DeleteMemberForm";
            Text = "DeleteMemberForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label7;
        private Button btnClose;
        private Button btnClear;
        private Button btnDelete;
        private Label label8;
        private TextBox txtMemberId;
    }
}