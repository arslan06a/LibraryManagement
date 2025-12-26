namespace LibraryManagement
{
    partial class DeleteBookForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeleteBookForm));
            label8 = new Label();
            txtBookId = new TextBox();
            btnClose = new Button();
            btnClear = new Button();
            btnDelete = new Button();
            label7 = new Label();
            SuspendLayout();
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.WhiteSmoke;
            label8.Font = new Font("Arial Black", 11.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.DodgerBlue;
            label8.Location = new Point(109, 145);
            label8.Name = "label8";
            label8.Size = new Size(75, 22);
            label8.TabIndex = 35;
            label8.Text = "Book ID";
            // 
            // txtBookId
            // 
            txtBookId.Location = new Point(219, 147);
            txtBookId.Name = "txtBookId";
            txtBookId.Size = new Size(178, 23);
            txtBookId.TabIndex = 34;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.WhiteSmoke;
            btnClose.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClose.ForeColor = Color.DodgerBlue;
            btnClose.Location = new Point(485, 285);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 29);
            btnClose.TabIndex = 38;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.WhiteSmoke;
            btnClear.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnClear.ForeColor = Color.DodgerBlue;
            btnClear.Location = new Point(298, 285);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 29);
            btnClear.TabIndex = 37;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.WhiteSmoke;
            btnDelete.Font = new Font("Arial Black", 9.75F, FontStyle.Bold | FontStyle.Italic);
            btnDelete.ForeColor = Color.DodgerBlue;
            btnDelete.Location = new Point(109, 285);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 29);
            btnDelete.TabIndex = 36;
            btnDelete.Text = "Delete Book";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.WhiteSmoke;
            label7.Font = new Font("Arial Black", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.DodgerBlue;
            label7.Location = new Point(240, 19);
            label7.Name = "label7";
            label7.Size = new Size(176, 33);
            label7.TabIndex = 39;
            label7.Text = "Delete Book";
            // 
            // DeleteBookForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 450);
            Controls.Add(label7);
            Controls.Add(btnClose);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(label8);
            Controls.Add(txtBookId);
            Name = "DeleteBookForm";
            Text = "DeleteBookForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label8;
        private TextBox txtBookId;
        private Button btnClose;
        private Button btnClear;
        private Button btnDelete;
        private Label label7;
    }
}