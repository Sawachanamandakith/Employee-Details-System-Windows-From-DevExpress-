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

namespace DXApplication1.PAL
{
    public partial class FRM_Location : DevExpress.XtraEditors.XtraForm
    {
        BLL.BLL_CS_Employee_Details bll = new BLL.BLL_CS_Employee_Details();

        public static string locationcode = "";  // variable
        string setdepcode = "";
        string setdivcode = "";

        public FRM_Location(string depcode, string divcode)
        {
            InitializeComponent();
            setdepcode = depcode;
            setdivcode = divcode;
        }

        private void gv_Location_DoubleClick(object sender, EventArgs e)
        {

        }

        private void FRM_Location_Load(object sender, EventArgs e)
        {
            gc_Location.DataSource = bll.GetLocations(setdepcode, setdivcode);
        }

        private void gv_Location_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
        {
            locationcode = gv_Location.GetFocusedRowCellDisplayText("Location_No").ToString();
            this.Close();
        }
    }
}


//public partial class FRM_Location : DevExpress.XtraEditors.XtraForm
//{
//    BLL.BLL_CS_Employee_Details bll = new BLL.BLL_CS_Employee_Details();

//    public static string locationcode = "";  // variable
//    public FRM_Location()
//    {
//        InitializeComponent();
//    }

//    private void gv_Location_DoubleClick(object sender, EventArgs e)
//    {

//    }

//    private void FRM_Location_Load(object sender, EventArgs e)
//    {
//        gc_Location.DataSource = bll.GetLocations();
//    }

//    private void gv_Location_RowClick(object sender, DevExpress.XtraGrid.Views.Grid.RowClickEventArgs e)
//    {
//        locationcode = gv_Location.GetFocusedRowCellDisplayText("Location_No").ToString();
//        this.Close();
//    }
//}
//}