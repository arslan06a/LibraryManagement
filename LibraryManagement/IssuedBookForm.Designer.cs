namespace LibraryManagement
{
    partial class IssuedBookForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IssuedBookForm));
            btnClose = new Button();
            btnRefresh = new Button();
            dgvIssuedBooks = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvIssuedBooks).BeginInit();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.WhiteSmoke;
            btnClose.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnClose.ForeColor = Color.Orange;
            btnClose.Location = new Point(113, 261);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(82, 33);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.WhiteSmoke;
            btnRefresh.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnRefresh.ForeColor = Color.Orange;
            btnRefresh.Location = new Point(113, 114);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(82, 33);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvIssuedBooks
            // 
            dgvIssuedBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIssuedBooks.Location = new Point(349, 12);
            dgvIssuedBooks.Name = "dgvIssuedBooks";
            dgvIssuedBooks.Size = new Size(350, 426);
            dgvIssuedBooks.TabIndex = 3;
            // 
            // IssuedBookForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(dgvIssuedBooks);
            Name = "IssuedBookForm";
            Text = "IssuedBookForm";
            ((System.ComponentModel.ISupportInitialize)dgvIssuedBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnClose;
        private Button btnRefresh;
        private DataGridView dgvIssuedBooks;
    }
}