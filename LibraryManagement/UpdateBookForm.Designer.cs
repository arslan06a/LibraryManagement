namespace LibraryManagement
{
    partial class UpdateBookForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UpdateBookForm));
            label7 = new Label();
            btnClose = new Button();
            btnClear = new Button();
            btnUpdate = new Button();
            label5 = new Label();
            label6 = new Label();
            label3 = new Label();
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            txtAuthor = new TextBox();
            txtTitle = new TextBox();
            txtAvailableQuantity = new TextBox();
            txtTotalQuantity = new TextBox();
            txtISBN = new TextBox();
            txtCategory = new TextBox();
            label8 = new Label();
            txtBookId = new TextBox();
            btnLoad = new Button();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.WhiteSmoke;
            label7.Font = new Font("Algerian", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Chocolate;
            label7.Location = new Point(257, 24);
            label7.Name = "label7";
            label7.Size = new Size(217, 30);
            label7.TabIndex = 31;
            label7.Text = "Update Books";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Gray;
            btnClose.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClose.ForeColor = Color.Transparent;
            btnClose.Location = new Point(670, 372);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 32);
            btnClose.TabIndex = 30;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gray;
            btnClear.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClear.ForeColor = Color.Transparent;
            btnClear.Location = new Point(467, 372);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 32);
            btnClear.TabIndex = 29;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Gray;
            btnUpdate.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnUpdate.ForeColor = Color.Transparent;
            btnUpdate.Location = new Point(670, 283);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(75, 32);
            btnUpdate.TabIndex = 28;
            btnUpdate.Text = "Update Book";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.WhiteSmoke;
            label5.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label5.ForeColor = Color.Chocolate;
            label5.Location = new Point(39, 350);
            label5.Name = "label5";
            label5.Size = new Size(110, 18);
            label5.TabIndex = 27;
            label5.Text = "Total Quantity";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.WhiteSmoke;
            label6.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label6.ForeColor = Color.Chocolate;
            label6.Location = new Point(39, 399);
            label6.Name = "label6";
            label6.Size = new Size(140, 18);
            label6.TabIndex = 26;
            label6.Text = "Available Quantity";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.WhiteSmoke;
            label3.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label3.ForeColor = Color.Chocolate;
            label3.Location = new Point(39, 238);
            label3.Name = "label3";
            label3.Size = new Size(75, 18);
            label3.TabIndex = 25;
            label3.Text = "Category";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.WhiteSmoke;
            label4.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label4.ForeColor = Color.Chocolate;
            label4.Location = new Point(39, 287);
            label4.Name = "label4";
            label4.Size = new Size(43, 18);
            label4.TabIndex = 24;
            label4.Text = "ISBN";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.WhiteSmoke;
            label2.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label2.ForeColor = Color.Chocolate;
            label2.Location = new Point(39, 186);
            label2.Name = "label2";
            label2.Size = new Size(57, 18);
            label2.TabIndex = 23;
            label2.Text = "Author";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.WhiteSmoke;
            label1.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = Color.Chocolate;
            label1.Location = new Point(39, 142);
            label1.Name = "label1";
            label1.Size = new Size(40, 18);
            label1.TabIndex = 22;
            label1.Text = "Title";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(217, 186);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(184, 23);
            txtAuthor.TabIndex = 21;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(217, 142);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(184, 23);
            txtTitle.TabIndex = 20;
            // 
            // txtAvailableQuantity
            // 
            txtAvailableQuantity.Location = new Point(217, 394);
            txtAvailableQuantity.Name = "txtAvailableQuantity";
            txtAvailableQuantity.Size = new Size(184, 23);
            txtAvailableQuantity.TabIndex = 19;
            // 
            // txtTotalQuantity
            // 
            txtTotalQuantity.Location = new Point(217, 345);
            txtTotalQuantity.Name = "txtTotalQuantity";
            txtTotalQuantity.Size = new Size(184, 23);
            txtTotalQuantity.TabIndex = 18;
            // 
            // txtISBN
            // 
            txtISBN.Location = new Point(217, 282);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(184, 23);
            txtISBN.TabIndex = 17;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(217, 233);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(184, 23);
            txtCategory.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.WhiteSmoke;
            label8.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            label8.ForeColor = Color.Chocolate;
            label8.Location = new Point(39, 101);
            label8.Name = "label8";
            label8.Size = new Size(64, 18);
            label8.TabIndex = 33;
            label8.Text = "Book ID";
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(217, 101);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(184, 23);
            txtBookId.TabIndex = 32;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.Gray;
            btnLoad.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnLoad.ForeColor = Color.Transparent;
            btnLoad.Location = new Point(467, 283);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(75, 32);
            btnLoad.TabIndex = 34;
            btnLoad.Text = "Load Book";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // UpdateBookForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLoad);
            Controls.Add(label8);
            Controls.Add(txtBookId);
            Controls.Add(label7);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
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
            Name = "UpdateBookForm";
            Text = "UpdateBookForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label7;
        private Button btnClose;
        private Button btnClear;
        private Button btnUpdate;
        private Label label5;
        private Label label6;
        private Label label3;
        private Label label4;
        private Label label2;
        private Label label1;
        private TextBox txtAuthor;
        private TextBox txtTitle;
        private TextBox txtAvailableQuantity;
        private TextBox txtTotalQuantity;
        private TextBox txtISBN;
        private TextBox txtCategory;
        private Label label8;
        private TextBox txtBookId;
        private Button btnLoad;
    }
}