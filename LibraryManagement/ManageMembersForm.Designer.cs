namespace LibraryManagement
{
    partial class ManageMembersForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageMembersForm));
            btnBack = new Button();
            btnViewMember = new Button();
            label2 = new Label();
            btnSearchMember = new Button();
            btnDeleteMember = new Button();
            btnUpdateMember = new Button();
            btnAddMember = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnBack
            // 
            btnBack.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.RoyalBlue;
            btnBack.Location = new Point(12, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(156, 31);
            btnBack.TabIndex = 23;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // btnViewMember
            // 
            btnViewMember.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnViewMember.ForeColor = Color.RoyalBlue;
            btnViewMember.Location = new Point(343, 346);
            btnViewMember.Name = "btnViewMember";
            btnViewMember.Size = new Size(156, 31);
            btnViewMember.TabIndex = 22;
            btnViewMember.Text = "View All Members";
            btnViewMember.UseVisualStyleBackColor = true;
            btnViewMember.Click += btnViewMember_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Black", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkOrange;
            label2.Location = new Point(78, 187);
            label2.Name = "label2";
            label2.Size = new Size(448, 30);
            label2.TabIndex = 21;
            label2.Text = "Select the action you want to perform";
            // 
            // btnSearchMember
            // 
            btnSearchMember.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnSearchMember.ForeColor = Color.RoyalBlue;
            btnSearchMember.Location = new Point(78, 346);
            btnSearchMember.Name = "btnSearchMember";
            btnSearchMember.Size = new Size(156, 31);
            btnSearchMember.TabIndex = 20;
            btnSearchMember.Text = "Search Member";
            btnSearchMember.UseVisualStyleBackColor = true;
            btnSearchMember.Click += btnSearchMember_Click;
            // 
            // btnDeleteMember
            // 
            btnDeleteMember.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnDeleteMember.ForeColor = Color.RoyalBlue;
            btnDeleteMember.Location = new Point(612, 261);
            btnDeleteMember.Name = "btnDeleteMember";
            btnDeleteMember.Size = new Size(156, 31);
            btnDeleteMember.TabIndex = 19;
            btnDeleteMember.Text = "Delete Member";
            btnDeleteMember.UseVisualStyleBackColor = true;
            btnDeleteMember.Click += btnDeleteMember_Click;
            // 
            // btnUpdateMember
            // 
            btnUpdateMember.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnUpdateMember.ForeColor = Color.RoyalBlue;
            btnUpdateMember.Location = new Point(343, 261);
            btnUpdateMember.Name = "btnUpdateMember";
            btnUpdateMember.Size = new Size(156, 31);
            btnUpdateMember.TabIndex = 18;
            btnUpdateMember.Text = "Update Member";
            btnUpdateMember.UseVisualStyleBackColor = true;
            btnUpdateMember.Click += btnUpdateBook_Click;
            // 
            // btnAddMember
            // 
            btnAddMember.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnAddMember.ForeColor = Color.RoyalBlue;
            btnAddMember.Location = new Point(78, 261);
            btnAddMember.Name = "btnAddMember";
            btnAddMember.Size = new Size(156, 31);
            btnAddMember.TabIndex = 17;
            btnAddMember.Text = "Add Member";
            btnAddMember.UseVisualStyleBackColor = true;
            btnAddMember.Click += btnAddBook_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkOrange;
            label1.Location = new Point(220, 34);
            label1.Name = "label1";
            label1.Size = new Size(334, 38);
            label1.TabIndex = 16;
            label1.Text = "Member Management";
            // 
            // ManageMembersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnViewMember);
            Controls.Add(label2);
            Controls.Add(btnSearchMember);
            Controls.Add(btnDeleteMember);
            Controls.Add(btnUpdateMember);
            Controls.Add(btnAddMember);
            Controls.Add(label1);
            Name = "ManageMembersForm";
            Text = "ManageMembersForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnBack;
        private Button btnViewMember;
        private Label label2;
        private Button btnSearchMember;
        private Button btnDeleteMember;
        private Button btnUpdateMember;
        private Button btnAddMember;
        private Label label1;
    }
}