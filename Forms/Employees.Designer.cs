namespace BankManagementSystem
{
    partial class Employees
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Employees));
            label1 = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            txtsalary = new TextBox();
            txtposition = new TextBox();
            txtemployeename = new TextBox();
            txtemployeeid = new TextBox();
            btndelete = new Button();
            btnupdate = new Button();
            btnadd = new Button();
            btnsave = new Button();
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
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(331, 35);
            label1.Name = "label1";
            label1.Size = new Size(140, 32);
            label1.TabIndex = 2;
            label1.Text = "EMPLOYEES";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 192, 0);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(1002, 99);
            panel1.TabIndex = 1;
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
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(txtsalary);
            panel2.Controls.Add(txtposition);
            panel2.Controls.Add(txtemployeename);
            panel2.Controls.Add(txtemployeeid);
            panel2.Controls.Add(btndelete);
            panel2.Controls.Add(btnupdate);
            panel2.Controls.Add(btnadd);
            panel2.Controls.Add(btnsave);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(1, 107);
            panel2.Name = "panel2";
            panel2.Size = new Size(550, 328);
            panel2.TabIndex = 2;
            // 
            // txtsalary
            // 
            txtsalary.Location = new Point(177, 185);
            txtsalary.Name = "txtsalary";
            txtsalary.Size = new Size(349, 23);
            txtsalary.TabIndex = 3;
            // 
            // txtposition
            // 
            txtposition.Location = new Point(177, 132);
            txtposition.Name = "txtposition";
            txtposition.Size = new Size(349, 23);
            txtposition.TabIndex = 2;
            // 
            // txtemployeename
            // 
            txtemployeename.Location = new Point(177, 82);
            txtemployeename.Name = "txtemployeename";
            txtemployeename.Size = new Size(349, 23);
            txtemployeename.TabIndex = 1;
            // 
            // txtemployeeid
            // 
            txtemployeeid.Location = new Point(177, 34);
            txtemployeeid.Name = "txtemployeeid";
            txtemployeeid.Size = new Size(349, 23);
            txtemployeeid.TabIndex = 0;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.FromArgb(0, 192, 0);
            btndelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btndelete.Location = new Point(409, 249);
            btndelete.Name = "btndelete";
            btndelete.Size = new Size(103, 46);
            btndelete.TabIndex = 8;
            btndelete.Text = "DELETE";
            btndelete.UseVisualStyleBackColor = false;
            btndelete.Click += btndelete_Click;
            // 
            // btnupdate
            // 
            btnupdate.BackColor = Color.FromArgb(0, 192, 0);
            btnupdate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnupdate.Location = new Point(279, 249);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(103, 46);
            btnupdate.TabIndex = 7;
            btnupdate.Text = "UPDATE";
            btnupdate.UseVisualStyleBackColor = false;
            btnupdate.Click += btnupdate_Click;
            // 
            // btnadd
            // 
            btnadd.BackColor = Color.FromArgb(0, 192, 0);
            btnadd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnadd.Location = new Point(152, 249);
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
            btnsave.Location = new Point(28, 249);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(103, 46);
            btnsave.TabIndex = 5;
            btnsave.Text = "SAVE";
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnsave_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(24, 187);
            label5.Name = "label5";
            label5.Size = new Size(59, 21);
            label5.TabIndex = 0;
            label5.Text = "Salary:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(24, 134);
            label4.Name = "label4";
            label4.Size = new Size(74, 21);
            label4.TabIndex = 0;
            label4.Text = "Position:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(24, 82);
            label3.Name = "label3";
            label3.Size = new Size(133, 21);
            label3.TabIndex = 0;
            label3.Text = "Employee_Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(24, 34);
            label2.Name = "label2";
            label2.Size = new Size(107, 21);
            label2.TabIndex = 0;
            label2.Text = "Employee_ID:";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(550, 107);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(453, 328);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 3;
            pictureBox2.TabStop = false;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(0, 435);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1004, 276);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Employees
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 711);
            Controls.Add(dataGridView1);
            Controls.Add(pictureBox2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Employees";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Employees";
            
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
        private DataGridView dataGridView1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private ComboBox cmbAccountID;
        private DateTimePicker dateTimePicker1;
        private Button btndelete;
        private Button btnupdate;
        private Button btnadd;
        private Button btnsave;
        private TextBox txtamount;
        private TextBox txttransactiontype;
        private TextBox txtemployeeid;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtsalary;
        private Label label1;
        private Panel panel1;
        private PictureBox pictureBox1;
       
        private Label label5;
     
        private TextBox txtposition;
        private TextBox txtemployeename;
    
    }
}