namespace BankManagementSystem
{
    partial class DashBoard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DashBoard));
            panel1 = new Panel();
            lblcustomer = new Label();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            panel3 = new Panel();
            lblloan = new Label();
            label3 = new Label();
            panel4 = new Panel();
            lblemployee = new Label();
            label4 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 192, 0);
            panel1.Controls.Add(lblcustomer);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(96, 172);
            panel1.Name = "panel1";
            panel1.Size = new Size(247, 170);
            panel1.TabIndex = 0;
            // 
            // lblcustomer
            // 
            lblcustomer.AutoSize = true;
            lblcustomer.BackColor = Color.White;
            lblcustomer.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblcustomer.Location = new Point(83, 92);
            lblcustomer.Name = "lblcustomer";
            lblcustomer.Size = new Size(0, 30);
            lblcustomer.TabIndex = 6;
            lblcustomer.Click += label5_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(26, 23);
            label2.Name = "label2";
            label2.Size = new Size(194, 32);
            label2.TabIndex = 5;
            label2.Text = "Total Customers:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(314, 33);
            label1.Name = "label1";
            label1.Size = new Size(160, 32);
            label1.TabIndex = 3;
            label1.Text = "DASHBOARD";
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(494, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(123, 99);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(0, 192, 0);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(3, 1);
            panel2.Name = "panel2";
            panel2.Size = new Size(1002, 99);
            panel2.TabIndex = 5;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(0, 192, 0);
            panel3.Controls.Add(lblloan);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(716, 172);
            panel3.Name = "panel3";
            panel3.Size = new Size(247, 170);
            panel3.TabIndex = 0;
            // 
            // lblloan
            // 
            lblloan.AutoSize = true;
            lblloan.BackColor = Color.White;
            lblloan.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblloan.Location = new Point(85, 92);
            lblloan.Name = "lblloan";
            lblloan.Size = new Size(0, 30);
            lblloan.TabIndex = 6;
            lblloan.Click += label5_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(42, 23);
            label3.Name = "label3";
            label3.Size = new Size(145, 32);
            label3.TabIndex = 5;
            label3.Text = "Total Loans:";
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(0, 192, 0);
            panel4.Controls.Add(lblemployee);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(417, 461);
            panel4.Name = "panel4";
            panel4.Size = new Size(247, 170);
            panel4.TabIndex = 0;
            // 
            // lblemployee
            // 
            lblemployee.AutoSize = true;
            lblemployee.BackColor = Color.White;
            lblemployee.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblemployee.Location = new Point(60, 97);
            lblemployee.Name = "lblemployee";
            lblemployee.Size = new Size(0, 30);
            lblemployee.TabIndex = 6;
            lblemployee.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(26, 23);
            label4.Name = "label4";
            label4.Size = new Size(195, 32);
            label4.TabIndex = 5;
            label4.Text = "Total Employees:";
            // 
            // DashBoard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1004, 711);
            Controls.Add(panel2);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "DashBoard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DashBoard";
            Load += DashBoard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label2;
        private Label lblcustomer;
        private Panel panel3;
        private Label label3;
        private Panel panel4;
        private Label label4;
        private Label lblloan;
        private Label lblemployee;
    }
}