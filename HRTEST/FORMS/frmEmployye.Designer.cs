namespace HRTEST.FORMS
{
    partial class frmEmployye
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
            groupBox1 = new GroupBox();
            txtID = new TextBox();
            btnEdit = new Button();
            btnDel = new Button();
            btnAdd = new Button();
            label5 = new Label();
            dtHIRE = new DateTimePicker();
            label4 = new Label();
            txtSAL = new TextBox();
            cmbDept = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            txtPhone = new TextBox();
            label1 = new Label();
            txtName = new TextBox();
            dgEMP = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgEMP).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtID);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnDel);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(dtHIRE);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtSAL);
            groupBox1.Controls.Add(cmbDept);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtPhone);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtName);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1229, 319);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "بيانات الموظف";
            // 
            // txtID
            // 
            txtID.Location = new Point(137, 29);
            txtID.Name = "txtID";
            txtID.Size = new Size(125, 27);
            txtID.TabIndex = 14;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(600, 240);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(142, 58);
            btnEdit.TabIndex = 13;
            btnEdit.Text = "تعديل";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDel
            // 
            btnDel.Location = new Point(404, 240);
            btnDel.Name = "btnDel";
            btnDel.Size = new Size(142, 58);
            btnDel.TabIndex = 12;
            btnDel.Text = "حذف";
            btnDel.UseVisualStyleBackColor = true;
            btnDel.Click += btnDel_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(796, 240);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(142, 58);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "إدخال";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(1115, 157);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 10;
            label5.Text = "تاريخ التعيين";
            // 
            // dtHIRE
            // 
            dtHIRE.Format = DateTimePickerFormat.Short;
            dtHIRE.Location = new Point(845, 157);
            dtHIRE.Name = "dtHIRE";
            dtHIRE.Size = new Size(250, 27);
            dtHIRE.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(745, 96);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 8;
            label4.Text = "المرتب";
            // 
            // txtSAL
            // 
            txtSAL.Location = new Point(468, 96);
            txtSAL.Name = "txtSAL";
            txtSAL.Size = new Size(257, 27);
            txtSAL.TabIndex = 7;
            // 
            // cmbDept
            // 
            cmbDept.FormattingEnabled = true;
            cmbDept.Location = new Point(489, 26);
            cmbDept.Name = "cmbDept";
            cmbDept.Size = new Size(236, 28);
            cmbDept.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(731, 29);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 5;
            label3.Text = "القسم";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1115, 96);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 3;
            label2.Text = "التلفون";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(838, 96);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(257, 27);
            txtPhone.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(1115, 29);
            label1.Name = "label1";
            label1.Size = new Size(44, 20);
            label1.TabIndex = 1;
            label1.Text = "الاسم";
            // 
            // txtName
            // 
            txtName.Location = new Point(838, 29);
            txtName.Name = "txtName";
            txtName.Size = new Size(257, 27);
            txtName.TabIndex = 0;
            // 
            // dgEMP
            // 
            dgEMP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgEMP.Location = new Point(12, 349);
            dgEMP.Name = "dgEMP";
            dgEMP.RowHeadersWidth = 51;
            dgEMP.Size = new Size(1229, 328);
            dgEMP.TabIndex = 1;
            dgEMP.CellClick += dgEMP_CellClick;
            // 
            // frmEmployye
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1253, 700);
            Controls.Add(dgEMP);
            Controls.Add(groupBox1);
            Name = "frmEmployye";
            Text = "frmEmployye";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgEMP).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtName;
        private DataGridView dgEMP;
        private Label label4;
        private TextBox txtSAL;
        private ComboBox cmbDept;
        private Label label3;
        private Label label2;
        private TextBox txtPhone;
        private Label label1;
        private Button btnEdit;
        private Button btnDel;
        private Button btnAdd;
        private Label label5;
        private DateTimePicker dtHIRE;
        private TextBox txtID;
    }
}