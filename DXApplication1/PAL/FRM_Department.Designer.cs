namespace DXApplication1.PAL
{
    partial class FRM_Department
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
            this.components = new System.ComponentModel.Container();
            this.gc_Department = new DevExpress.XtraGrid.GridControl();
            this.dALDSEmployeeDetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dAL_DS_Employee_Details = new DXApplication1.DAL.DataSource.DAL_DS_Employee_Details();
            this.gv_Department = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colDepartmentNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDepartmentName = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gc_Department)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dALDSEmployeeDetailsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dAL_DS_Employee_Details)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Department)).BeginInit();
            this.SuspendLayout();
            // 
            // gc_Department
            // 
            this.gc_Department.DataMember = "tbl_HRM_DEPARTMENT_DETAILS";
            this.gc_Department.DataSource = this.dALDSEmployeeDetailsBindingSource;
            this.gc_Department.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gc_Department.Location = new System.Drawing.Point(10, 24);
            this.gc_Department.MainView = this.gv_Department;
            this.gc_Department.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gc_Department.Name = "gc_Department";
            this.gc_Department.Size = new System.Drawing.Size(577, 328);
            this.gc_Department.TabIndex = 0;
            this.gc_Department.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gv_Department});
            this.gc_Department.Click += new System.EventHandler(this.gc_Department_Click);
            // 
            // dALDSEmployeeDetailsBindingSource
            // 
            this.dALDSEmployeeDetailsBindingSource.DataSource = this.dAL_DS_Employee_Details;
            this.dALDSEmployeeDetailsBindingSource.Position = 0;
            // 
            // dAL_DS_Employee_Details
            // 
            this.dAL_DS_Employee_Details.DataSetName = "DAL_DS_Employee_Details";
            this.dAL_DS_Employee_Details.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gv_Department
            // 
            this.gv_Department.ColumnPanelRowHeight = 32;
            this.gv_Department.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colDepartmentNo,
            this.colDepartmentName});
            this.gv_Department.DetailHeight = 284;
            this.gv_Department.GridControl = this.gc_Department;
            this.gv_Department.Name = "gv_Department";
            this.gv_Department.OptionsBehavior.Editable = false;
            this.gv_Department.OptionsFind.AlwaysVisible = true;
            this.gv_Department.OptionsView.ShowGroupPanel = false;
            this.gv_Department.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.True;
            this.gv_Department.OptionsView.ShowIndicator = false;
            this.gv_Department.RowHeight = 21;
            this.gv_Department.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gv_Department_RowClick);
            this.gv_Department.DetailTabStyle += new System.EventHandler<DevExpress.XtraGrid.Views.Grid.DetailTabStyleEventArgs>(this.gv_Department_DetailTabStyle);
            this.gv_Department.DoubleClick += new System.EventHandler(this.FRM_Department_Load);
            // 
            // colDepartmentNo
            // 
            this.colDepartmentNo.AppearanceCell.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colDepartmentNo.AppearanceCell.Options.UseFont = true;
            this.colDepartmentNo.AppearanceCell.Options.UseTextOptions = true;
            this.colDepartmentNo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colDepartmentNo.AppearanceHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colDepartmentNo.AppearanceHeader.Options.UseFont = true;
            this.colDepartmentNo.AppearanceHeader.Options.UseTextOptions = true;
            this.colDepartmentNo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colDepartmentNo.Caption = "Department No";
            this.colDepartmentNo.FieldName = "Department_No";
            this.colDepartmentNo.MinWidth = 21;
            this.colDepartmentNo.Name = "colDepartmentNo";
            this.colDepartmentNo.Visible = true;
            this.colDepartmentNo.VisibleIndex = 0;
            this.colDepartmentNo.Width = 81;
            // 
            // colDepartmentName
            // 
            this.colDepartmentName.AppearanceCell.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colDepartmentName.AppearanceCell.Options.UseFont = true;
            this.colDepartmentName.AppearanceHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colDepartmentName.AppearanceHeader.Options.UseFont = true;
            this.colDepartmentName.AppearanceHeader.Options.UseTextOptions = true;
            this.colDepartmentName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colDepartmentName.Caption = "Department Name";
            this.colDepartmentName.FieldName = "Department_Name";
            this.colDepartmentName.MinWidth = 21;
            this.colDepartmentName.Name = "colDepartmentName";
            this.colDepartmentName.Visible = true;
            this.colDepartmentName.VisibleIndex = 1;
            this.colDepartmentName.Width = 81;
            // 
            // FRM_Department
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(594, 354);
            this.Controls.Add(this.gc_Department);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.LookAndFeel.SkinName = "Metropolis";
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FRM_Department";
            this.Text = "Department";
            this.Load += new System.EventHandler(this.FRM_Department_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gc_Department)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dALDSEmployeeDetailsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dAL_DS_Employee_Details)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Department)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gc_Department;
        private DevExpress.XtraGrid.Views.Grid.GridView gv_Department;
        private DevExpress.XtraGrid.Columns.GridColumn colDepartmentNo;
        private DevExpress.XtraGrid.Columns.GridColumn colDepartmentName;
        private System.Windows.Forms.BindingSource dALDSEmployeeDetailsBindingSource;
        private DAL.DataSource.DAL_DS_Employee_Details dAL_DS_Employee_Details;
    }
}