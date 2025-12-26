namespace LibraryManagement
{
    partial class ManageBooksForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageBooksForm));
            btnViewBooks = new Button();
            label2 = new Label();
            btnSearchBook = new Button();
            btnDeleteBook = new Button();
            btnUpdateBook = new Button();
            btnAddBook = new Button();
            label1 = new Label();
            btnBack = new Button();
            SuspendLayout();
            // 
            // btnViewBooks
            // 
            btnViewBooks.BackColor = Color.LightSkyBlue;
            btnViewBooks.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnViewBooks.ForeColor = Color.Black;
            btnViewBooks.Location = new Point(312, 389);
            btnViewBooks.Name = "btnViewBooks";
            btnViewBooks.Size = new Size(156, 31);
            btnViewBooks.TabIndex = 14;
            btnViewBooks.Text = "View All Books";
            btnViewBooks.UseVisualStyleBackColor = false;
            btnViewBooks.Click += btnViewBooks_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LightSkyBlue;
            label2.Font = new Font("Arial Black", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(47, 151);
            label2.Name = "label2";
            label2.Size = new Size(448, 30);
            label2.TabIndex = 13;
            label2.Text = "Select the action you want to perform";
            // 
            // btnSearchBook
            // 
            btnSearchBook.BackColor = Color.LightSkyBlue;
            btnSearchBook.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnSearchBook.ForeColor = Color.Black;
            btnSearchBook.Location = new Point(47, 389);
            btnSearchBook.Name = "btnSearchBook";
            btnSearchBook.Size = new Size(156, 31);
            btnSearchBook.TabIndex = 12;
            btnSearchBook.Text = "Search Book";
            btnSearchBook.UseVisualStyleBackColor = false;
            btnSearchBook.Click += btnSearchBook_Click;
            // 
            // btnDeleteBook
            // 
            btnDeleteBook.BackColor = Color.LightSkyBlue;
            btnDeleteBook.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnDeleteBook.ForeColor = Color.Black;
            btnDeleteBook.Location = new Point(581, 304);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(156, 31);
            btnDeleteBook.TabIndex = 11;
            btnDeleteBook.Text = "Delete Book";
            btnDeleteBook.UseVisualStyleBackColor = false;
            btnDeleteBook.Click += btnDeleteBook_Click;
            // 
            // btnUpdateBook
            // 
            btnUpdateBook.BackColor = Color.LightSkyBlue;
            btnUpdateBook.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnUpdateBook.ForeColor = Color.Black;
            btnUpdateBook.Location = new Point(312, 304);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(156, 31);
            btnUpdateBook.TabIndex = 10;
            btnUpdateBook.Text = "Update Book";
            btnUpdateBook.UseVisualStyleBackColor = false;
            btnUpdateBook.Click += btnUpdateBook_Click;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.LightSkyBlue;
            btnAddBook.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic);
            btnAddBook.ForeColor = Color.Black;
            btnAddBook.Location = new Point(47, 304);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(156, 31);
            btnAddBook.TabIndex = 9;
            btnAddBook.Text = "Add Book";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LightSkyBlue;
            label1.Font = new Font("Arial Black", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(245, 42);
            label1.Name = "label1";
            label1.Size = new Size(308, 38);
            label1.TabIndex = 8;
            label1.Text = "Books Management";
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.LightSkyBlue;
            btnBack.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnBack.ForeColor = Color.Black;
            btnBack.Location = new Point(2, 12);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(156, 31);
            btnBack.TabIndex = 15;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // ManageBooksForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(btnViewBooks);
            Controls.Add(label2);
            Controls.Add(btnSearchBook);
            Controls.Add(btnDeleteBook);
            Controls.Add(btnUpdateBook);
            Controls.Add(btnAddBook);
            Controls.Add(label1);
            Name = "ManageBooksForm";
            Text = "ManageBooksForm";
            Load += ManageBooksForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnViewBooks;
        private Label label2;
        private Button btnSearchBook;
        private Button btnDeleteBook;
        private Button btnUpdateBook;
        private Button btnAddBook;
        private Label label1;
        private Button btnBack;
    }
}