namespace HelloWorldDB
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Name = new TextBox();
            City = new TextBox();
            Mobile = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            Update = new Button();
            Delete = new Button();
            Show = new Button();
            Insert = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Name
            // 
            Name.Location = new Point(375, 54);
            Name.Name = "Name";
            Name.Size = new Size(100, 23);
            Name.TabIndex = 0;
            // 
            // City
            // 
            City.Location = new Point(380, 110);
            City.Name = "City";
            City.Size = new Size(100, 23);
            City.TabIndex = 1;
            // 
            // Mobile
            // 
            Mobile.Location = new Point(377, 158);
            Mobile.Name = "Mobile";
            Mobile.Size = new Size(100, 23);
            Mobile.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(280, 56);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 3;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(283, 100);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 4;
            label2.Text = "City";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(279, 166);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 5;
            label3.Text = "Mobile";
            // 
            // Update
            // 
            Update.Location = new Point(357, 221);
            Update.Name = "Update";
            Update.Size = new Size(75, 23);
            Update.TabIndex = 6;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = true;
            // 
            // Delete
            // 
            Delete.Location = new Point(459, 223);
            Delete.Name = "Delete";
            Delete.Size = new Size(75, 23);
            Delete.TabIndex = 7;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = true;
            // 
            // Show
            // 
            Show.Location = new Point(588, 224);
            Show.Name = "Show";
            Show.Size = new Size(75, 23);
            Show.TabIndex = 8;
            Show.Text = "Show";
            Show.UseVisualStyleBackColor = true;
            // 
            // Insert
            // 
            Insert.Location = new Point(251, 215);
            Insert.Name = "Insert";
            Insert.Size = new Size(75, 23);
            Insert.TabIndex = 9;
            Insert.Text = "Insert";
            Insert.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(251, 262);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(240, 150);
            dataGridView1.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Controls.Add(Insert);
            Controls.Add(Show);
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Mobile);
            Controls.Add(City);
            Controls.Add(Name);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Name;
        private TextBox City;
        private TextBox Mobile;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button Update;
        private Button Delete;
        private Button Show;
        private Button Insert;
        private DataGridView dataGridView1;
    }
}
