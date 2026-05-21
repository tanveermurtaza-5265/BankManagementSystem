namespace BankManagementSystem
{
    partial class Customer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Customer));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel2 = new Panel();
            btndelete = new Button();
            btnupdate = new Button();
            btnadd = new Button();
            btnsave = new Button();
            txtaddress = new TextBox();
            txtemail = new TextBox();
            txtphone = new TextBox();
            txtcustomername = new TextBox();
            txtcustomerid = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            pictureBox2 = new PictureBox();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 192, 0);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1002, 99);
            panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(506, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(123, 99);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(331, 35);
            label1.Name = "label1";
            label1.Size = new Size(148, 32);
            label1.TabIndex = 2;
            label1.Text = "CUSTOMERS";
           
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(btndelete);
            panel2.Controls.Add(btnupdate);
            panel2.Controls.Add(btnadd);
            panel2.Controls.Add(btnsave);
            panel2.Controls.Add(txtaddress);
            panel2.Controls.Add(txtemail);
            panel2.Controls.Add(txtphone);
            panel2.Controls.Add(txtcustomername);
            panel2.Controls.Add(txtcustomerid);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(2, 100);
            panel2.Name = "panel2";
            panel2.Size = new Size(550, 381);
            panel2.TabIndex = 1;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.FromArgb(0, 192, 0);
            btndelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btndelete.Location = new Point(406, 307);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(103, 46);
            btndelete.TabIndex = 8;
            btndelete.Text = "DELETE";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click_1;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = Color.FromArgb(0, 192, 0);
            btnupdate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnupdate.Location = new Point(281, 307);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(103, 46);
            btnupdate.TabIndex = 7;
            btnupdate.Text = "UPDATE";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Click += btnupdate_Click_1;
            // 
            // btnadd
            // 
            btnadd.BackColor = Color.FromArgb(0, 192, 0);
            btnadd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnadd.Location = new Point(155, 307);
            btnadd.Name = "btnadd";
            btnadd.Size = new Size(103, 46);
            btnadd.TabIndex = 6;
            btnadd.Text = "ADD";
            btnadd.UseVisualStyleBackColor = false;
            btnadd.Click += btnadd_Click;
            // 
            // btnsave
            // 
            btnsave.BackColor = Color.FromArgb(0, 192, 0);
            btnsave.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnsave.Location = new Point(28, 307);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(103, 46);
            btnsave.TabIndex = 5;
            btnsave.Text = "SAVE";
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnsave_Click;
            // 
            // txtaddress
            // 
            txtaddress.Location = new Point(182, 240);
            txtaddress.Multiline = true;
            txtaddress.Name = "txtaddress";
            txtaddress.Size = new Size(313, 61);
            txtaddress.TabIndex = 4;
            // 
            // txtemail
            // 
            txtemail.Location = new Point(182, 185);
            txtemail.Name = "txtemail";
            txtemail.Size = new Size(313, 23);
            txtemail.TabIndex = 3;
            // 
            // txtphone
            // 
            txtphone.Location = new Point(182, 132);
            txtphone.Name = "txtphone";
            txtphone.Size = new Size(313, 23);
            txtphone.TabIndex = 2;
            // 
            // txtcustomername
            // 
            txtcustomername.Location = new Point(182, 80);
            txtcustomername.Name = "txtcustomername";
            txtcustomername.Size = new Size(313, 23);
            txtcustomername.TabIndex = 1;
            // 
            // txtcustomerid
            // 
            txtcustomerid.Location = new Point(182, 32);
            txtcustomerid.Name = "txtcustomerid";
            txtcustomerid.Size = new Size(313, 23);
            txtcustomerid.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(24, 242);
            label6.Name = "label6";
            label6.Size = new Size(71, 21);
            label6.TabIndex = 0;
            label6.Text = "Address:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(24, 187);
            label5.Name = "label5";
            label5.Size = new Size(55, 21);
            label5.TabIndex = 0;
            label5.Text = "Email:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(24, 134);
            label4.Name = "label4";
            label4.Size = new Size(59, 21);
            label4.TabIndex = 0;
            label4.Text = "Phone:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(24, 82);
            label3.Name = "label3";
            label3.Size = new Size(133, 21);
            label3.TabIndex = 0;
            label3.Text = "Customer_Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 34);
            label2.Name = "label2";
            label2.Size = new Size(107, 21);
            label2.TabIndex = 0;
            label2.Text = "Customer_ID:";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(552, 101);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(453, 380);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(0, 470);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1004, 241);
            dataGridView1.TabIndex = 3;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Customer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 711);
            Controls.Add(dataGridView1);
            Controls.Add(pictureBox2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Customer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customer";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Label label2;
        private Button btnsave;
        private TextBox txtaddress;
        private TextBox txtemail;
        private TextBox txtphone;
        private TextBox txtcustomername;
        private TextBox txtcustomerid;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btndelete;
        private Button btnupdate;
        private Button btnadd;
        private PictureBox pictureBox2;
        private DataGridView dataGridView1;
    }
}