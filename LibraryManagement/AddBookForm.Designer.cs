namespace LibraryManagement
{
    partial class AddBookForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddBookForm));
            txtCategory = new TextBox();
            txtISBN = new TextBox();
            txtAvailableQuantity = new TextBox();
            txtTotalQuantity = new TextBox();
            txtAuthor = new TextBox();
            txtTitle = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnAdd = new Button();
            btnClear = new Button();
            btnClose = new Button();
            label7 = new Label();
            SuspendLayout();
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(185, 214);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(143, 23);
            txtCategory.TabIndex = 0;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(185, 263);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(143, 23);
            txtISBN.TabIndex = 1;
            // 
            // txtAvailableQuantity
            // 
            txtAvailableQuantity.Location = new Point(185, 375);
            txtAvailableQuantity.Name = "txtAvailableQuantity";
            txtAvailableQuantity.Size = new Size(143, 23);
            txtAvailableQuantity.TabIndex = 3;
            // 
            // txtTotalQuantity
            // 
            txtTotalQuantity.Location = new Point(185, 326);
            txtTotalQuantity.Name = "txtTotalQuantity";
            txtTotalQuantity.Size = new Size(143, 23);
            txtTotalQuantity.TabIndex = 2;
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(185, 166);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(143, 23);
            txtAuthor.TabIndex = 5;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(185, 106);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(143, 23);
            txtTitle.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.IndianRed;
            label1.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Transparent;
            label1.Location = new Point(39, 107);
            label1.Name = "label1";
            label1.Size = new Size(40, 18);
            label1.TabIndex = 6;
            label1.Text = "Title";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.IndianRed;
            label2.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Transparent;
            label2.Location = new Point(39, 167);
            label2.Name = "label2";
            label2.Size = new Size(57, 18);
            label2.TabIndex = 7;
            label2.Text = "Author";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.IndianRed;
            label3.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Transparent;
            label3.Location = new Point(39, 219);
            label3.Name = "label3";
            label3.Size = new Size(75, 18);
            label3.TabIndex = 9;
            label3.Text = "Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.IndianRed;
            label4.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Transparent;
            label4.Location = new Point(39, 268);
            label4.Name = "label4";
            label4.Size = new Size(43, 18);
            label4.TabIndex = 8;
            label4.Text = "ISBN";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.IndianRed;
            label5.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.Transparent;
            label5.Location = new Point(39, 331);
            label5.Name = "label5";
            label5.Size = new Size(110, 18);
            label5.TabIndex = 11;
            label5.Text = "Total Quantity";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.IndianRed;
            label6.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Transparent;
            label6.Location = new Point(39, 380);
            label6.Name = "label6";
            label6.Size = new Size(140, 18);
            label6.TabIndex = 10;
            label6.Text = "Available Quantity";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.IndianRed;
            btnAdd.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.Transparent;
            btnAdd.Location = new Point(423, 229);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 33);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Add Book";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.IndianRed;
            btnClear.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.Transparent;
            btnClear.Location = new Point(597, 229);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 33);
            btnClear.TabIndex = 13;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.IndianRed;
            btnClose.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnClose.ForeColor = Color.Transparent;
            btnClose.Location = new Point(423, 319);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 30);
            btnClose.TabIndex = 14;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.IndianRed;
            label7.Font = new Font("Arial Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Transparent;
            label7.Location = new Point(298, 9);
            label7.Name = "label7";
            label7.Size = new Size(156, 33);
            label7.TabIndex = 15;
            label7.Text = "Add Books";
            // 
            // AddBookForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnAdd);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAuthor);
            Controls.Add(txtTitle);
            Controls.Add(txtAvailableQuantity);
            Controls.Add(txtTotalQuantity);
            Controls.Add(txtISBN);
            Controls.Add(txtCategory);
            Name = "AddBookForm";
            Text = "AddBookForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCategory;
        private TextBox txtISBN;
        private TextBox txtAvailableQuantity;
        private TextBox txtTotalQuantity;
        private TextBox txtAuthor;
        private TextBox txtTitle;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnAdd;
        private Button btnClear;
        private Button btnClose;
        private Label label7;
    }
}