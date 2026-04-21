using HRTEST.Models.Entity;
using HRTEST.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HRTEST.FORMS
{
    public partial class frmEmployye : Form
    {
        private int selectedId;
        public frmEmployye()
        {
            InitializeComponent();
            txtID.ReadOnly = true;
            LoadDepartments();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgEMP.DataSource = EMPservices.GetAl().Select(e => new
            {
                Id           = e.Id,
                الاسم        = e.Name,
                الهاتف       = e.PhoneNumber,
                الراتب       = e.Salary,
                تاريخ_التعيين = e.HireDate.ToShortDateString(),
                القسم        = e.Department != null ? e.Department.Name : "—",
            }).ToList();
        }

        private void LoadDepartments()
        {
            var depts = EMPservices.GetAllDepartments();
            cmbDept.DataSource = depts;
            cmbDept.DisplayMember = "Name";
            cmbDept.ValueMember = "Id";
            cmbDept.SelectedIndex = -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("يرجى إدخال اسم الموظف");
                return;
            }
            if (!decimal.TryParse(txtSAL.Text, out decimal salary))
            {
                MessageBox.Show("يرجى إدخال راتب صحيح");
                return;
            }

            var emp = new Employee
            {
                Name = txtName.Text,
                PhoneNumber = txtPhone.Text,
                Salary = salary,
                HireDate = dtHIRE.Value,
                DeptID = cmbDept.SelectedValue != null ? (int?)cmbDept.SelectedValue : null,
            };

            EMPservices.Add(emp);
            RefreshGrid();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("يرجى اختيار موظف من الجدول أولاً");
                return;
            }
            if (!decimal.TryParse(txtSAL.Text, out decimal salary))
            {
                MessageBox.Show("يرجى إدخال راتب صحيح");
                return;
            }

            var emp = new Employee
            {
                Id = selectedId,
                Name = txtName.Text,
                PhoneNumber = txtPhone.Text,
                Salary = salary,
                HireDate = dtHIRE.Value,
                DeptID = cmbDept.SelectedValue != null ? (int?)cmbDept.SelectedValue : null,
            };
            EMPservices.Update(emp);
            RefreshGrid();
        }

        private void btnDel_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("يرجى اختيار موظف من الجدول أولاً");
                return;
            }

            var confirm = MessageBox.Show("هل أنت متأكد من حذف هذا الموظف؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            EMPservices.Delete(selectedId);
            selectedId = 0;
            txtID.Text = "";
            RefreshGrid();
        }


        private void dgEMP_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var emp = EMPservices.GetbyID((int)dgEMP.Rows[e.RowIndex].Cells["Id"].Value);
                if (emp == null) return;

                selectedId = emp.Id;
                txtID.Text = emp.Id.ToString();
                txtName.Text = emp.Name;
                txtPhone.Text = emp.PhoneNumber ?? "";
                txtSAL.Text = emp.Salary.ToString();
                dtHIRE.Value = emp.HireDate == default ? DateTime.Now : emp.HireDate;
                cmbDept.SelectedValue = emp.DeptID ?? (object)DBNull.Value;
            }
        }
    }
}
