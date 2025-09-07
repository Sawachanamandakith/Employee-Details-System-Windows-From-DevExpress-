namespace DXApplication1.PAL
{
    partial class FRM_Location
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
            this.gc_Location = new DevExpress.XtraGrid.GridControl();
            this.dALDSEmployeeDetailsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dAL_DS_Employee_Details = new DXApplication1.DAL.DataSource.DAL_DS_Employee_Details();
            this.gv_Location = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colLocationNo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colLocationName = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gc_Location)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dALDSEmployeeDetailsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dAL_DS_Employee_Details)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Location)).BeginInit();
            this.SuspendLayout();
            // 
            // gc_Location
            // 
            this.gc_Location.DataMember = "tbl_HRM_LOCATION_DETAILS";
            this.gc_Location.DataSource = this.dALDSEmployeeDetailsBindingSource;
            this.gc_Location.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gc_Location.Location = new System.Drawing.Point(10, 10);
            this.gc_Location.MainView = this.gv_Location;
            this.gc_Location.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.gc_Location.Name = "gc_Location";
            this.gc_Location.Size = new System.Drawing.Size(625, 303);
            this.gc_Location.TabIndex = 0;
            this.gc_Location.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gv_Location});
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
            // gv_Location
            // 
            this.gv_Location.ColumnPanelRowHeight = 32;
            this.gv_Location.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colLocationNo,
            this.colLocationName});
            this.gv_Location.DetailHeight = 284;
            this.gv_Location.GridControl = this.gc_Location;
            this.gv_Location.Name = "gv_Location";
            this.gv_Location.OptionsBehavior.Editable = false;
            this.gv_Location.OptionsFind.AlwaysVisible = true;
            this.gv_Location.OptionsView.ShowGroupPanel = false;
            this.gv_Location.OptionsView.ShowHorizontalLines = DevExpress.Utils.DefaultBoolean.True;
            this.gv_Location.OptionsView.ShowIndicator = false;
            this.gv_Location.RowHeight = 21;
            this.gv_Location.RowClick += new DevExpress.XtraGrid.Views.Grid.RowClickEventHandler(this.gv_Location_RowClick);
            this.gv_Location.DoubleClick += new System.EventHandler(this.gv_Location_DoubleClick);
            // 
            // colLocationNo
            // 
            this.colLocationNo.AppearanceCell.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colLocationNo.AppearanceCell.Options.UseFont = true;
            this.colLocationNo.AppearanceCell.Options.UseTextOptions = true;
            this.colLocationNo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colLocationNo.AppearanceHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colLocationNo.AppearanceHeader.Options.UseFont = true;
            this.colLocationNo.AppearanceHeader.Options.UseTextOptions = true;
            this.colLocationNo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colLocationNo.Caption = "Location Code";
            this.colLocationNo.FieldName = "Location_No";
            this.colLocationNo.MinWidth = 21;
            this.colLocationNo.Name = "colLocationNo";
            this.colLocationNo.Visible = true;
            this.colLocationNo.VisibleIndex = 0;
            this.colLocationNo.Width = 147;
            // 
            // colLocationName
            // 
            this.colLocationName.AppearanceCell.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colLocationName.AppearanceCell.Options.UseFont = true;
            this.colLocationName.AppearanceHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.colLocationName.AppearanceHeader.Options.UseFont = true;
            this.colLocationName.AppearanceHeader.Options.UseTextOptions = true;
            this.colLocationName.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colLocationName.Caption = "Location Name";
            this.colLocationName.FieldName = "Location_Name";
            this.colLocationName.MinWidth = 21;
            this.colLocationName.Name = "colLocationName";
            this.colLocationName.Visible = true;
            this.colLocationName.VisibleIndex = 1;
            this.colLocationName.Width = 476;
            // 
            // FRM_Location
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(661, 323);
            this.Controls.Add(this.gc_Location);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.LookAndFeel.SkinName = "Metropolis";
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FRM_Location";
            this.Text = "Location";
            this.Load += new System.EventHandler(this.FRM_Location_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gc_Location)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dALDSEmployeeDetailsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dAL_DS_Employee_Details)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Location)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraGrid.GridControl gc_Location;
        private DevExpress.XtraGrid.Views.Grid.GridView gv_Location;
        private System.Windows.Forms.BindingSource dALDSEmployeeDetailsBindingSource;
        private DAL.DataSource.DAL_DS_Employee_Details dAL_DS_Employee_Details;
        private DevExpress.XtraGrid.Columns.GridColumn colLocationNo;
        private DevExpress.XtraGrid.Columns.GridColumn colLocationName;
    }
}