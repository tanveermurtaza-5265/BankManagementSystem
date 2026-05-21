namespace BankManagementSystem
{
    partial class Loan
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Loan));
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            pictureBox2 = new PictureBox();
            panel2 = new Panel();
            cmbCustomerName = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            btndelete = new Button();
            btnupdate = new Button();
            btnadd = new Button();
            btnsave = new Button();
            txtinterestrate = new TextBox();
            txtamount = new TextBox();
            txtloantype = new TextBox();
            txtloanid = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel2.SuspendLayout();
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
            panel1.TabIndex = 3;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(489, 0);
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
            label1.Location = new Point(388, 38);
            label1.Name = "label1";
            label1.Size = new Size(79, 32);
            label1.TabIndex = 2;
            label1.Text = "LOAN";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(551, 102);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(453, 403);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 5;
            pictureBox2.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(cmbCustomerName);
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(btndelete);
            panel2.Controls.Add(btnupdate);
            panel2.Controls.Add(btnadd);
            panel2.Controls.Add(btnsave);
            panel2.Controls.Add(txtinterestrate);
            panel2.Controls.Add(txtamount);
            panel2.Controls.Add(txtloantype);
            panel2.Controls.Add(txtloanid);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(2, 102);
            panel2.Name = "panel2";
            panel2.Size = new Size(550, 404);
            panel2.TabIndex = 4;
            // 
            // cmbCustomerName
            // 
            cmbCustomerName.FormattingEnabled = true;
            cmbCustomerName.Location = new Point(182, 284);
            cmbCustomerName.Name = "cmbCustomerName";
            cmbCustomerName.Size = new Size(313, 23);
            cmbCustomerName.TabIndex = 12;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(182, 235);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(313, 23);
            dateTimePicker1.TabIndex = 11;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.FromArgb(0, 192, 0);
            btndelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btndelete.Location = new Point(412, 335);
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
            btnupdate.Location = new Point(280, 335);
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
            btnadd.Location = new Point(155, 335);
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
            btnsave.Location = new Point(24, 335);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(103, 46);
            btnsave.TabIndex = 5;
            btnsave.Text = "SAVE";
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnsave_Click;
            // 
            // txtinterestrate
            // 
            txtinterestrate.Location = new Point(182, 185);
            txtinterestrate.Name = "txtinterestrate";
            txtinterestrate.Size = new Size(313, 23);
            txtinterestrate.TabIndex = 3;
            // 
            // txtamount
            // 
            txtamount.Location = new Point(182, 132);
            txtamount.Name = "txtamount";
            txtamount.Size = new Size(313, 23);
            txtamount.TabIndex = 2;
            // 
            // txtloantype
            // 
            txtloantype.Location = new Point(182, 80);
            txtloantype.Name = "txtloantype";
            txtloantype.Size = new Size(313, 23);
            txtloantype.TabIndex = 1;
            // 
            // txtloanid
            // 
            txtloanid.Location = new Point(182, 32);
            txtloanid.Name = "txtloanid";
            txtloanid.Size = new Size(313, 23);
            txtloanid.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.Location = new Point(24, 286);
            label7.Name = "label7";
            label7.Size = new Size(133, 21);
            label7.TabIndex = 0;
            label7.Text = "Customer_Name:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(24, 235);
            label6.Name = "label6";
            label6.Size = new Size(91, 21);
            label6.TabIndex = 0;
            label6.Text = "Loan_Date:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(24, 187);
            label5.Name = "label5";
            label5.Size = new Size(109, 21);
            label5.TabIndex = 0;
            label5.Text = "Interest_Rate:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(24, 134);
            label4.Name = "label4";
            label4.Size = new Size(72, 21);
            label4.TabIndex = 0;
            label4.Text = "Amount:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(24, 82);
            label3.Name = "label3";
            label3.Size = new Size(90, 21);
            label3.TabIndex = 0;
            label3.Text = "Loan_Type:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(28, 34);
            label2.Name = "label2";
            label2.Size = new Size(73, 21);
            label2.TabIndex = 0;
            label2.Text = "Loan_ID:";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(0, 502);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1004, 209);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // Loan
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 711);
            Controls.Add(dataGridView1);
            Controls.Add(panel1);
            Controls.Add(pictureBox2);
            Controls.Add(panel2);
            Name = "Loan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Loan";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private PictureBox pictureBox2;
        private Panel panel2;
        private Button btndelete;
        private Button btnupdate;
        private Button btnadd;
        private Button btnsave;
        private TextBox txtinterestrate;
        private TextBox txtamount;
        private TextBox txtloantype;
        private TextBox txtloanid;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private DataGridView dataGridView1;
        private Label label7;
        private DateTimePicker dateTimePicker1;
        private ComboBox cmbCustomerName;
    }
}