namespace HRTEST.FORMS
{
    partial class frmLogin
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
            components = new System.ComponentModel.Container();
            btnLogin = new Button();
            txtUser = new TextBox();
            txtPW = new TextBox();
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            errorProvider1 = new ErrorProvider(components);
            progressBar1 = new ProgressBar();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(217, 112);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(146, 48);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "دخــــــول";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtUser
            // 
            txtUser.Location = new Point(46, 46);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(317, 27);
            txtUser.TabIndex = 1;
            // 
            // txtPW
            // 
            txtPW.Location = new Point(46, 79);
            txtPW.Name = "txtPW";
            txtPW.Size = new Size(317, 27);
            txtPW.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(395, 49);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 3;
            label1.Text = "اسم المستخدم";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(395, 86);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 4;
            label2.Text = "كلمة المرور";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(progressBar1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtPW);
            groupBox1.Controls.Add(txtUser);
            groupBox1.Controls.Add(btnLogin);
            groupBox1.Location = new Point(130, 96);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(554, 217);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(217, 166);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(146, 29);
            progressBar1.Style = ProgressBarStyle.Marquee;
            progressBar1.TabIndex = 5;
            progressBar1.Visible = false;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Cursor = Cursors.IBeam;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "واجهه الدخول";
            Load += frmLogin_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLogin;
        private TextBox txtUser;
        private TextBox txtPW;
        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private ErrorProvider errorProvider1;
        private ProgressBar progressBar1;
    }
}