using HRTEST.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HRTEST.FORMS
{
    public partial class frmLogin : Form
    {
        private UsersServices _service = new UsersServices();
        
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtUser.Text) )
            {
               errorProvider1.SetError(txtUser, "يرجى التأكد من البيانات");
                txtUser.Focus();
                return;
            }
            if ( string.IsNullOrEmpty(txtPW.Text))
            {
                 errorProvider1.SetError(txtPW, "يرجى التأكد من البيانات");
                txtPW.Focus();
                return;
            }
            else
            {
                try
                {
                    btnLogin.Enabled = false;
                    btnLogin.Text = "جاري تسجيل الدخول...";
                    progressBar1.Style = ProgressBarStyle.Marquee;
                    progressBar1.MarqueeAnimationSpeed = 30;
                    progressBar1.Visible = true;
                    var user = _service.Login(txtUser.Text, txtPW.Text);

                    if (user != null)
                    {
                        MessageBox.Show($"أهلا و مرحباً {user.Employee.Name}");

                        frmEmployye frm = new frmEmployye();
                        frm.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("يرجى التأكد من البيانات");
                        btnLogin.Enabled = true;
                        btnLogin.Text = "تسجيل الدخول";
                        progressBar1.Style = ProgressBarStyle.Blocks;
                        progressBar1.Visible = false;
                    }
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }
    }
}
