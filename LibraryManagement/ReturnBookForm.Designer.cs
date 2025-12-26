namespace LibraryManagement
{
    partial class ReturnBookForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReturnBookForm));
            dgvIssuedBooks = new DataGridView();
            btnReturn = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvIssuedBooks).BeginInit();
            SuspendLayout();
            // 
            // dgvIssuedBooks
            // 
            dgvIssuedBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIssuedBooks.Location = new Point(301, 12);
            dgvIssuedBooks.Name = "dgvIssuedBooks";
            dgvIssuedBooks.Size = new Size(350, 426);
            dgvIssuedBooks.TabIndex = 0;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.DarkGray;
            btnReturn.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnReturn.ForeColor = Color.Brown;
            btnReturn.Location = new Point(56, 114);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(75, 35);
            btnReturn.TabIndex = 1;
            btnReturn.Text = "Return Book";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.DarkGray;
            btnClose.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnClose.ForeColor = Color.Brown;
            btnClose.Location = new Point(56, 261);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 35);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // ReturnBookForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClose);
            Controls.Add(btnReturn);
            Controls.Add(dgvIssuedBooks);
            Name = "ReturnBookForm";
            Text = "ReturnBookForm";
            ((System.ComponentModel.ISupportInitialize)dgvIssuedBooks).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvIssuedBooks;
        private Button btnReturn;
        private Button btnClose;
    }
}