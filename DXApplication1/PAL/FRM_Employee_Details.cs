using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using DXApplication1.BLL;
using DXApplication1.PAL;

namespace DXApplication1
{
    public partial class Form1 : DevExpress.XtraEditors.XtraForm
    {
        BLL_CS_Employee_Details bll = new BLL_CS_Employee_Details();
        public Form1()
        {
            InitializeComponent();
           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            DataTable dt = bll.getEmployeeDetails();
            gc_EmployeeDetails.DataSource = dt;


            cmbsex.Properties.Items.Clear();
            cmbsex.Properties.Items.Add("Male");
            cmbsex.Properties.Items.Add("Female");
            //cmbsex.SelectedIndex = 0;

            
            cmbtitle.Properties.Items.Clear();
            cmbtitle.Properties.Items.Add("Mr");
            cmbtitle.Properties.Items.Add("Mrs");
            cmbtitle.Properties.Items.Add("Dr");
            //cmbtitle.SelectedIndex = 0;

            dtpBirthDate.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dtpBirthDate.Properties.DisplayFormat.FormatString = "dd-MMM-yy";

            dtpBirthDate.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            dtpBirthDate.Properties.EditFormat.FormatString = "dd-MMM-yy";
            dtpBirthDate.Properties.Mask.EditMask = "dd-MMM-yy";

            cmbmaritalStatus.Properties.Items.Clear();
            cmbmaritalStatus.Properties.Items.Add("Single");
            cmbmaritalStatus.Properties.Items.Add("Married");
            cmbmaritalStatus.Properties.Items.Add("Divorced");
            //cmbmaritalStatus.SelectedIndex = 0;    // open form selector emty

        }
        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtinitials.Text))
            {
                MessageBox.Show("Initials is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtinitials.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtfirstName.Text))
            {
                MessageBox.Show("First Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfirstName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtlastName.Text))
            {
                MessageBox.Show("Last Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtlastName.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtaddress1.Text))
            {
                MessageBox.Show("Address 1 is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtaddress1.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtaddress2.Text))
            {
                MessageBox.Show("Address 2 is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtaddress2.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Location is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocation.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDepartment.Text))
            {
                MessageBox.Show("Department is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDepartment.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDivision.Text))
            {
                MessageBox.Show("Division is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDivision.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtcity.Text))
            {
                MessageBox.Show("City is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcity.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtreportName.Text))
            {
                MessageBox.Show("Report Name is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtreportName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtnidNo.Text))
            {
                MessageBox.Show("NID No is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtnidNo.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtcontactAddress.Text))
            {
                MessageBox.Show("Contact Address is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtcontactAddress.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtemployeeCategory.Text))
            {
                MessageBox.Show("Employee Category is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtemployeeCategory.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtworkCategory.Text))
            {
                MessageBox.Show("Work Category is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtworkCategory.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtfirstEmployer.Text))
            {
                MessageBox.Show("First Employer is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtfirstEmployer.Focus();
                return false;
            }

            if (cmbsex.SelectedIndex < 0)
            {
                MessageBox.Show("Please select Gender.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbsex.Focus();
                return false;
            }

            if (cmbtitle.SelectedIndex < 0)
            {
                MessageBox.Show("Please select Title.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbtitle.Focus();
                return false;
            }

            if (cmbmaritalStatus.SelectedIndex < 0)
            {
                MessageBox.Show("Please select Marital Status.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbmaritalStatus.Focus();
                return false;
            }
            if (dtpBirthDate.EditValue == null)
            {
                MessageBox.Show("Birth date is required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpBirthDate.Focus();
                return false;
            }
            //if (dtpBirthDate.DateTime > DateTime.Now.AddYears(-18))
            //{
            //    MessageBox.Show("Employee must be at least 18 years old.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    dtpBirthDate.Focus();
            //    return false;
            //}
            return true;
        }
        private void calendarControl1_Click(object sender, EventArgs e)
        {

        }
        private void ClearForm()
        {
            txtserviceNo.Text = "";
            txtfirstName.Text = "";
            txtlastName.Text = "";
            txtaddress1.Text = "";
            txtaddress2.Text = "";
            txtLocation.Text = "";
            txtDepartment.Text = "";
            txtDivision.Text = "";
            txtcity.Text = "";
            txtreportName.Text = "";
            txtnidNo.Text = "";
            txtinitials.Text = "";
            txtcontactAddress.Text = "";
            txtemployeeCategory.Text = "";
            txtworkCategory.Text = "";
            txtfirstEmployer.Text = "";
            cmbsex.Text ="" ;
            cmbtitle.Text  = "";
            cmbmaritalStatus.Text  = "";
            //dtpBirthDate.DateTime = DateTime.Now.AddYears(-25);
            dtpBirthDate.EditValue = null;


        }

        private void labelControl10_Click(object sender, EventArgs e)
        {

        }

        private void gridControlDivision_Click(object sender, EventArgs e)
        {

        }

        private void txtDivision_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void txtDivision_Properties_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                panelDivision.Visible = true; 

                DataTable dt = bll.GetDivisions(); 
                gc_Division.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading division data: " + ex.Message);
            }
        }
        private void gc_Division_DoubleClick(object sender, EventArgs e)
        {

            GridView view = gc_Division.FocusedView as GridView;
            if (view == null) return;

            int rowHandle = view.FocusedRowHandle;
            if (rowHandle >= 0)
            {
                string divisionName = view.GetRowCellValue(rowHandle, "Division_Name")?.ToString();
                string divisionId = view.GetRowCellValue(rowHandle, "Division_No")?.ToString();

                txtDivision.Text = divisionId;
                txtDivision.Tag = divisionId;

                panelDivision.Visible = false;
            }
        }

        private void txtLocation_Properties_DoubleClick(object sender, EventArgs e)
        {

        }

        private void txtDepartment_Properties_DoubleClick(object sender, EventArgs e)
        {

        }

        private void gc_EmployeeDetails_Click(object sender, EventArgs e)
        {
            GridView view = gc_EmployeeDetails.FocusedView as GridView;
            if (view == null || view.FocusedRowHandle < 0) return;

            string service_No = view.GetFocusedRowCellDisplayText("Service No");
            string first_Name = view.GetFocusedRowCellDisplayText("First Name");
            string last_Name = view.GetFocusedRowCellDisplayText("Last Name");
            string initials = view.GetFocusedRowCellDisplayText("Initials");
            string Nic_no = view.GetFocusedRowCellDisplayText("NIC NO");
            string Address_1 = view.GetFocusedRowCellDisplayText("Address 1");
            string Address_2 = view.GetFocusedRowCellDisplayText("Address 2");
            string city = view.GetFocusedRowCellDisplayText("City");
            string report_name = view.GetFocusedRowCellDisplayText("Report Name");
            string department = view.GetFocusedRowCellDisplayText("Department");
            string division = view.GetFocusedRowCellDisplayText("Division");
            string location = view.GetFocusedRowCellDisplayText("Location");

            txtserviceNo.Text = service_No;
            txtfirstName.Text = first_Name;
            txtlastName.Text = last_Name;
            txtinitials.Text = initials;
            txtnidNo.Text = Nic_no;
            txtaddress1.Text = Address_1;
            txtaddress2.Text = Address_2;
            txtcity.Text = city;
            txtreportName.Text = report_name;
            txtDepartment.Text = department;
            txtDivision.Text = division;
            txtLocation.Text = location;


        }

        private void txtLocation_DoubleClick(object sender, EventArgs e)
        {
            //PAL.FRM_Location fRM_Location = new PAL.FRM_Location();
            //fRM_Location.ShowDialog();
            string depcode = txtDepartment.Text;
            string divcode = txtDivision.Text;

            new FRM_Location(depcode, divcode).ShowDialog();

            if (FRM_Location.locationcode !="")
            {
                txtLocation.Text = FRM_Location.locationcode;
            }
        }

        private void txtDepartment_DoubleClick(object sender, EventArgs e)
        {

            //PAL.FRM_Department fRM_Department = new PAL.FRM_Department();
            //fRM_Department.ShowDialog();                                   // per.. version show form
            string divcode = txtDivision.Text;
            new FRM_Department(divcode).ShowDialog();


            if (FRM_Department.departmentcode !="")
            {
                txtDepartment.Text = FRM_Department.departmentcode;
            }
        }

        private void labelControl21_Click(object sender, EventArgs e)
        {

        }

        private void panelControl3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelControl17_Click(object sender, EventArgs e)
        {

        }

        private void txtfirstEmployer_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void txtserviceNo_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void dtpBirthDate_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void labelControl8_Click(object sender, EventArgs e)
        {

        }

        private void txtlastName_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void labelControl16_Click(object sender, EventArgs e)
        {

        }

        private void txtcontactAddress_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void txtDepartment_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void labelControl22_Click(object sender, EventArgs e)
        {

        }

        private void labelControl11_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }

        private void panelControl1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateForm())
            {
                // !
                //return;              // validate call

                //string serviceNo = txtserviceNo.Text.Trim();
                string serviceNo = bll.GetNextServiceNo();
                string firstName = txtfirstName.Text.Trim();
                string lastName = txtlastName.Text.Trim();
                string address1 = txtaddress1.Text.Trim();
                string address2 = txtaddress2.Text.Trim();
                string locationNo = txtLocation.Text.Trim();
                string departmentNo = txtDepartment.Text.Trim();
                string divisionNo = txtDivision.Text.Trim();
                string city = txtcity.Text.Trim();
                string reportName = txtreportName.Text.Trim();
                // 
                string maritalStatus = cmbmaritalStatus.SelectedItem?.ToString();
                switch (maritalStatus)
                {
                    case "Single":
                        maritalStatus = "S";
                        break;
                    case "Married":
                        maritalStatus = "M";
                        break;
                    case "Divorced":
                        maritalStatus = "D";
                        break;
                }
                string nidNo = txtnidNo.Text.Trim();
                //
                string sex = cmbsex.SelectedItem?.ToString();
                switch (sex)
                {
                    case "Male":
                        sex = "M";
                        break;
                    case "Female":
                        sex = "F";
                        break;
                }
                string initials = txtinitials.Text.Trim();
                string title = cmbtitle.SelectedItem?.ToString();
                string birthDate = dtpBirthDate.DateTime.ToString("dd-MMM-yy");
                string contactAddress1 = txtcontactAddress.Text.Trim();
                string employeeCategory = txtemployeeCategory.Text.Trim();
                string workCategory = txtworkCategory.Text.Trim();
                string firstEmployer = txtfirstEmployer.Text.Trim();



                bll.AddEmployeeDetails(
                    serviceNo, firstName, lastName, address1, address2, locationNo, departmentNo, divisionNo, city,
                    reportName, maritalStatus, nidNo, sex, initials, title, birthDate,
                    contactAddress1, employeeCategory, workCategory, firstEmployer
                );

                //MessageBox.Show("Employee added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //serviceNo = txtserviceNo.Text.Trim();
                txtserviceNo.Text = serviceNo;
                XtraMessageBox.Show(this.LookAndFeel, "Employee added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
           
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnDivisionclose_Click(object sender, EventArgs e)
        {
           
              panelDivision.Hide();
        }
    }
}
