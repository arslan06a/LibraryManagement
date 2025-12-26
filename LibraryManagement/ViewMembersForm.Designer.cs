namespace LibraryManagement
{
    partial class ViewMembersForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewMembersForm));
            label7 = new Label();
            dgvMembers = new DataGridView();
            btnClose = new Button();
            btnRefresh = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvMembers).BeginInit();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Black", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.OrangeRed;
            label7.Location = new Point(214, 9);
            label7.Name = "label7";
            label7.Size = new Size(235, 38);
            label7.TabIndex = 45;
            label7.Text = "View Members";
            // 
            // dgvMembers
            // 
            dgvMembers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembers.Location = new Point(278, 91);
            dgvMembers.Name = "dgvMembers";
            dgvMembers.Size = new Size(461, 382);
            dgvMembers.TabIndex = 44;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.DarkOrange;
            btnClose.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClose.ForeColor = Color.WhiteSmoke;
            btnClose.Location = new Point(52, 310);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 34);
            btnClose.TabIndex = 43;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.DarkOrange;
            btnRefresh.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnRefresh.ForeColor = Color.WhiteSmoke;
            btnRefresh.Location = new Point(52, 186);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 35);
            btnRefresh.TabIndex = 42;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // ViewMembersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(dgvMembers);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Name = "ViewMembersForm";
            Text = "ViewMembersForm";
            ((System.ComponentModel.ISupportInitialize)dgvMembers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label7;
        private DataGridView dgvMembers;
        private Button btnClose;
        private Button btnRefresh;
    }
}