namespace BankManagementSystem
{
    partial class MainMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenu));
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel3 = new Panel();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnlogout = new Button();
            button5 = new Button();
            button4 = new Button();
            button3 = new Button();
            bncustomer = new Button();
            button2 = new Button();
            btnaccount = new Button();
            panel4 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 192, 0);
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(-4, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1359, 130);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Location = new Point(3, 137);
            panel2.Name = "panel2";
            panel2.Size = new Size(194, 664);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(391, 48);
            label1.Name = "label1";
            label1.Size = new Size(340, 32);
            label1.TabIndex = 1;
            label1.Text = "BANK MANAGEMENT SYSTEM";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(746, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(132, 130);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.Fixed3D;
            panel3.Controls.Add(pictureBox3);
            panel3.Controls.Add(pictureBox2);
            panel3.Controls.Add(btnlogout);
            panel3.Controls.Add(button5);
            panel3.Controls.Add(button4);
            panel3.Controls.Add(button3);
            panel3.Controls.Add(bncustomer);
            panel3.Controls.Add(button2);
            panel3.Controls.Add(btnaccount);
            panel3.Location = new Point(-4, 127);
            panel3.Name = "panel3";
            panel3.Size = new Size(234, 755);
            panel3.TabIndex = 1;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(231, 1);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(275, 183);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 3;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(85, -2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(78, 95);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // btnlogout
            // 
            btnlogout.BackColor = Color.FromArgb(0, 192, 0);
            btnlogout.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnlogout.Location = new Point(24, 656);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(194, 65);
            btnlogout.TabIndex = 0;
            btnlogout.Text = "LOG OUT";
            btnlogout.UseVisualStyleBackColor = false;
            btnlogout.Click += btnlogout_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(0, 192, 0);
            button5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button5.Location = new Point(24, 562);
            button5.Name = "button5";
            button5.Size = new Size(194, 65);
            button5.TabIndex = 0;
            button5.Text = "DASHBOARD";
            button5.UseVisualStyleBackColor = false;
            button5.Click += btndashboard_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(0, 192, 0);
            button4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button4.Location = new Point(24, 476);
            button4.Name = "button4";
            button4.Size = new Size(194, 65);
            button4.TabIndex = 0;
            button4.Text = "EMPLOYEE";
            button4.UseVisualStyleBackColor = false;
            button4.Click += btnemployees_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(0, 192, 0);
            button3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button3.Location = new Point(24, 388);
            button3.Name = "button3";
            button3.Size = new Size(194, 65);
            button3.TabIndex = 0;
            button3.Text = "LOAN";
            button3.UseVisualStyleBackColor = false;
            button3.Click += btnloan_Click;
            // 
            // bncustomer
            // 
            bncustomer.BackColor = Color.FromArgb(0, 192, 0);
            bncustomer.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            bncustomer.Location = new Point(24, 105);
            bncustomer.Name = "bncustomer";
            bncustomer.Size = new Size(194, 65);
            bncustomer.TabIndex = 0;
            bncustomer.Text = "CUSTOMER";
            bncustomer.UseVisualStyleBackColor = false;
            bncustomer.Click += bncustomer_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 192, 0);
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.Location = new Point(24, 297);
            button2.Name = "button2";
            button2.Size = new Size(194, 65);
            button2.TabIndex = 0;
            button2.Text = "TRANSACTION";
            button2.UseVisualStyleBackColor = false;
            button2.Click += btntransaction_Click;
            // 
            // btnaccount
            // 
            btnaccount.BackColor = Color.FromArgb(0, 192, 0);
            btnaccount.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnaccount.Location = new Point(24, 201);
            btnaccount.Name = "btnaccount";
            btnaccount.Size = new Size(194, 65);
            btnaccount.TabIndex = 0;
            btnaccount.Text = "ACCOUNT";
            btnaccount.UseVisualStyleBackColor = false;
            btnaccount.Click += btnaccounts_Click;
            // 
            // panel4
            // 
            panel4.BackgroundImage = (Image)resources.GetObject("panel4.BackgroundImage");
            panel4.BackgroundImageLayout = ImageLayout.Stretch;
            panel4.Location = new Point(231, 130);
            panel4.Name = "panel4";
            panel4.Size = new Size(1122, 753);
            panel4.TabIndex = 2;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1353, 877);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Name = "MainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MainMenu";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label1;
        private Panel panel3;
        private Button btnaccount;
        private Button btnlogout;
        private Button button5;
        private Button button4;
        private Button button3;
        private Button bncustomer;
        private Button button2;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
        private Panel panel4;
    }
}