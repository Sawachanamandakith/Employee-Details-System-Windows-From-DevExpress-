using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DXApplication1.BLL; //ad bll


namespace DXApplication1.PAL
{
    public partial class FRM_Department : DevExpress.XtraEditors.XtraForm
    {

        BLL.BLL_CS_Employee_Details bll = new BLL.BLL_CS_Employee_Details();

        public static string departmentcode = "";
        string setdivcode = "";

        public FRM_Department(string divcode)
        {
            InitializeComponent();
            setdivcode = divcode;
        }

        private void FRM_Department_Load(object sender, EventArgs e)
        {
            gc_Department.DataSource = bll.GetDepartments(setdivcode);
        }

        private void gv_Department_DetailTabStyle(object sender, DevExpress.XtraGrid.Views.Grid.DetailTabStyleEventArgs e)
        {
            
        }

        private void gc_Department_Click(object sender, EventArgs e)
        {

        }

        private void gv_Department_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            departmentcode = gv_Department.GetFocusedRowCellDisplayText("Department_No").ToString();

            this.Close();

        }
    }
}