namespace BankManagementSystem
{
    partial class Accounts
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Accounts));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            cmbCustomerName = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            btndelete = new Button();
            btnupdate = new Button();
            btnadd = new Button();
            btnsave = new Button();
            txtbalance = new TextBox();
            txtaccounttype = new TextBox();
            txtaccountid = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(510, 3);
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
            label1.Location = new Point(345, 32);
            label1.Name = "label1";
            label1.Size = new Size(139, 32);
            label1.TabIndex = 2;
            label1.Text = "ACCOUNTS";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(0, 192, 0);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1002, 99);
            panel1.TabIndex = 1;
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
            panel2.Controls.Add(txtbalance);
            panel2.Controls.Add(txtaccounttype);
            panel2.Controls.Add(txtaccountid);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(0, 109);
            panel2.Name = "panel2";
            panel2.Size = new Size(1003, 344);
            panel2.TabIndex = 4;
            // 
            // cmbCustomerName
            // 
            cmbCustomerName.FormattingEnabled = true;
            cmbCustomerName.Location = new Point(465, 204);
            cmbCustomerName.Name = "cmbCustomerName";
            cmbCustomerName.Size = new Size(313, 23);
            cmbCustomerName.TabIndex = 10;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(465, 161);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(313, 23);
            dateTimePicker1.TabIndex = 9;
            // 
            // btndelete
            // 
            btndelete.BackColor = Color.FromArgb(0, 192, 0);
            btndelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btndelete.Location = new Point(733, 267);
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
            btnupdate.Location = new Point(592, 267);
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
            btnadd.Location = new Point(443, 267);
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
            btnsave.Location = new Point(289, 267);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(103, 46);
            btnsave.TabIndex = 5;
            btnsave.Text = "SAVE";
            btnsave.UseVisualStyleBackColor = false;
            btnsave.Click += btnsave_Click;
            // 
            // txtbalance
            // 
            txtbalance.Location = new Point(465, 116);
            txtbalance.Name = "txtbalance";
            txtbalance.Size = new Size(313, 23);
            txtbalance.TabIndex = 2;
            // 
            // txtaccounttype
            // 
            txtaccounttype.Location = new Point(465, 71);
            txtaccounttype.Name = "txtaccounttype";
            txtaccounttype.Size = new Size(313, 23);
            txtaccounttype.TabIndex = 1;
            // 
            // txtaccountid
            // 
            txtaccountid.Location = new Point(465, 32);
            txtaccountid.Name = "txtaccountid";
            txtaccountid.Size = new Size(313, 23);
            txtaccountid.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label6.Location = new Point(281, 202);
            label6.Name = "label6";
            label6.Size = new Size(133, 21);
            label6.TabIndex = 0;
            label6.Text = "Customer_Name:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.Location = new Point(281, 161);
            label5.Name = "label5";
            label5.Size = new Size(111, 21);
            label5.TabIndex = 0;
            label5.Text = "Date_Opened:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.Location = new Point(281, 118);
            label4.Name = "label4";
            label4.Size = new Size(71, 21);
            label4.TabIndex = 0;
            label4.Text = "Balance:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.Location = new Point(281, 73);
            label3.Name = "label3";
            label3.Size = new Size(113, 21);
            label3.TabIndex = 0;
            label3.Text = "Account_Type:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.Location = new Point(281, 32);
            label2.Name = "label2";
            label2.Size = new Size(96, 21);
            label2.TabIndex = 0;
            label2.Text = "Account_ID:";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Bottom;
            dataGridView1.Location = new Point(0, 459);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1004, 252);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // Accounts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1004, 711);
            Controls.Add(dataGridView1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Accounts";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Accounts";
 
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Panel panel1;
        private Panel panel2;
        private Button btndelete;
        private Button btnupdate;
        private Button btnadd;
        private Button btnsave;
        private TextBox txtbalance;
        private TextBox txtaccounttype;
        private TextBox txtaccountid;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private Label label6;
        private ComboBox cmbCustomerName;
        private DataGridView dataGridView1;
    }
}