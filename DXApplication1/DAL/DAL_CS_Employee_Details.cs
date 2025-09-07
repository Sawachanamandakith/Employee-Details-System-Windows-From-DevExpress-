using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.OracleClient;

namespace DXApplication1.DAL
{
    class DAL_CS_Employee_Details
    {
        public DataTable Employee_Details()
        {
            DataSource.DAL_DS_Employee_Details ds = new DataSource.DAL_DS_Employee_Details();
            DataTable dt = ds.tbl_emp_details;
            DBconnect.connect();

            string getemployee = @"SELECT 
                                        CED_SERVICE_NO,
                                        CED_FIRST_NAME,
                                        CED_LAST_NAME,
                                        CED_INITIALS,
                                        CED_NID_NO,
                                        CED_HOME_ADDRESS_1,
                                        CED_HOME_ADDRESS_2,
                                        CED_CONTACT_CITY,
                                        CED_DEPARTMENT_CODE,
                                        CED_DIVISION_CODE,
                                        CED_LOCATION_CODE,
                                        CED_REPORT_NAME         
       
                                 FROm Employee_details ";

            OracleDataReader odrYr = DBconnect.readtable(getemployee);
            while (odrYr.Read())
            {
                DataRow r = dt.NewRow();
                r["Service No"] = odrYr["CED_SERVICE_NO"].ToString();
                r["First Name"] = odrYr["CED_FIRST_NAME"].ToString();
                r["Last Name"] = odrYr["CED_LAST_NAME"].ToString();
                r["Initials"] = odrYr["CED_INITIALS"].ToString();
                r["NIC NO"] = odrYr["CED_NID_NO"].ToString();
                r["Address 1"] = odrYr["CED_HOME_ADDRESS_1"].ToString();
                r["Address 2"] = odrYr["CED_HOME_ADDRESS_2"].ToString();
                r["City"] = odrYr["CED_CONTACT_CITY"].ToString();
                r["Department"] = odrYr["CED_DEPARTMENT_CODE"].ToString();
                r["Division"] = odrYr["CED_DIVISION_CODE"].ToString();
                r["Location"] = odrYr["CED_LOCATION_CODE"].ToString();
                r["Report Name"] = odrYr["CED_REPORT_NAME"].ToString();
               
                dt.Rows.Add(r);

            }
            odrYr.Close();
            DBconnect.disconnect();

            return dt;
        }

        // insert 
        public bool InsertEmployeeDetails(

        string serviceNo, string firstName, string lastName, string address1, string address2, string locationNo, string departmentNo,
        string divisionNo, string city, string reportName, string maritalStatus, string nidNo, string sex, string initials,
        string title, string birthDate, string contactAddress1, string employeeCategory, string workCategory, string firstEmployer)
        {
            Boolean save = false;
            DBconnect.connect();
            string updateQuery = @"UPDATE Employee_details SET

        CED_FIRST_NAME =     '" + firstName + @"',
        CED_HOME_ADDRESS_1 = '" + address1 + @"',
        CED_LAST_NAME =      '" + lastName + @"',
        CED_LOCATION_CODE =  '" + locationNo + @"',
        CED_DEPARTMENT_CODE = '" + departmentNo + @"',
        CED_DIVISION_CODE =   '" + divisionNo + @"',
        CED_HOME_ADDRESS_2 =  '" + address2 + @"',
        CED_CONTACT_CITY =    '" + city + @"',
        CED_REPORT_NAME =     '" + reportName + @"',
        CED_MARITAL_STATUS =  '" + maritalStatus + @"',
        CED_NID_NO =          '" + nidNo + @"',
        CED_SEX =             '" + sex + @"',
        CED_INITIALS =        '" + initials + @"',
        CED_TITLE =           '" + title + @"',
        CED_BIRTH_DATE =          TO_DATE('" + birthDate + @"', 'DD-MON-RR'),
        CED_CONTACT_ADDRESS_1 =   '" + contactAddress1 + @"',
        CED_EMPLOYEE_CATEGORY =   '" + employeeCategory + @"',
        CED_WORK_CATEGORY =       '" + workCategory + @"',
        CED_FIRST_EMPLOYER =      '" + firstEmployer + @"'

        WHERE 

        CED_SERVICE_NO = '" + serviceNo + @"'";

            save = DBconnect.AddEditDel(updateQuery);

            if (!save)
            {
                string insertQuery = @"INSERT INTO Employee_details 
        (
            CED_SERVICE_NO,
            CED_FIRST_NAME,
            CED_HOME_ADDRESS_1,
            CED_LAST_NAME,
            CED_LOCATION_CODE,
            CED_DEPARTMENT_CODE,
            CED_DIVISION_CODE,
            CED_HOME_ADDRESS_2,
            CED_CONTACT_CITY,
            CED_REPORT_NAME,
            CED_MARITAL_STATUS,
            CED_NID_NO,
            CED_SEX,
            CED_INITIALS,
            CED_TITLE,
            CED_BIRTH_DATE,
            CED_CONTACT_ADDRESS_1,
            CED_EMPLOYEE_CATEGORY,
            CED_WORK_CATEGORY,
            CED_FIRST_EMPLOYER
        ) 
        VALUES (

            '" + serviceNo + @"',
            '" + firstName + @"',
            '" + address1 + @"',
            '" + lastName + @"',
            '" + locationNo + @"',
            '" + departmentNo + @"',
            '" + divisionNo + @"',
            '" + address2 + @"',
            '" + city + @"',
            '" + reportName + @"',
            '" + maritalStatus + @"',
            '" + nidNo + @"',
            '" + sex + @"',
            '" + initials + @"',
            '" + title + @"',
            TO_DATE('" + birthDate + @"', 'DD-MON-RR'),
            '" + contactAddress1 + @"',
            '" + employeeCategory + @"',
            '" + workCategory + @"',
            '" + firstEmployer + @"'
        )";
                DBconnect.AddEditDel(insertQuery);
        }

        DBconnect.disconnect();
            return save ;
        }

        //update
        public void UpdateEmployeeDetails(
        string serviceNo, string firstName, string lastName, string address1, string address2, string locationNo, string departmentNo,
        string divisionNo, string city, string reportName, string maritalStatus, string nidNo, string sex, string initials,
        string title, string birthDate, string contactAddress1, string employeeCategory, string workCategory, string firstEmployer)
        {
            DBconnect.connect();

            string updateQuery = @"UPDATE Employee_details SET

        CED_FIRST_NAME =     '" + firstName + @"',
        CED_HOME_ADDRESS_1 = '" + address1 + @"',
        CED_LAST_NAME =      '" + lastName + @"',
        CED_LOCATION_CODE =  '" + locationNo + @"',
        CED_DEPARTMENT_CODE = '" + departmentNo + @"',
        CED_DIVISION_CODE =   '" + divisionNo + @"',
        CED_HOME_ADDRESS_2 =  '" + address2 + @"',
        CED_CONTACT_CITY =    '" + city + @"',
        CED_REPORT_NAME =     '" + reportName + @"',
        CED_MARITAL_STATUS =  '" + maritalStatus + @"',
        CED_NID_NO =          '" + nidNo + @"',
        CED_SEX =             '" + sex + @"',
        CED_INITIALS =        '" + initials + @"',
        CED_TITLE =           '" + title + @"',
        CED_BIRTH_DATE =          TO_DATE('" + birthDate + @"', 'DD-MON-RR'),
        CED_CONTACT_ADDRESS_1 =   '" + contactAddress1 + @"',
        CED_EMPLOYEE_CATEGORY =   '" + employeeCategory + @"',
        CED_WORK_CATEGORY =       '" + workCategory + @"',
        CED_FIRST_EMPLOYER =      '" + firstEmployer + @"'

        WHERE 

        CED_SERVICE_NO = '" + serviceNo + @"'";

            DBconnect.AddEditDel(updateQuery);
            DBconnect.disconnect();
        }
        public string GetNextServiceNo()
        {
            DataSource.DAL_DS_Employee_Details ds = new DataSource.DAL_DS_Employee_Details();
            DBconnect.connect();

            string SerNO = "";
            string query = @"SELECT (NVL(MAX(CED_SERVICE_NO), 0) + 1)as serviceno FROM Employee_details";

            OracleDataReader odrYr = DBconnect.readtable(query);
           
            while (odrYr.Read())
            {

                SerNO = odrYr["serviceno"].ToString();
               
            }
            odrYr.Close();

            DBconnect.disconnect();
            return SerNO;
        }

        // panel division
        public DataTable GetDivisions()
        {
            DataSource.DAL_DS_Employee_Details ds = new DataSource.DAL_DS_Employee_Details();
            DBconnect.connect();
            //DataTable dt = ds.tbl_emp_details;
            DataTable dt = ds.tbl_HRM_DIVISION_DETAILS;

            string query = "SELECT hdd_div_code,hdd_div_desc FROM  HRM_DIVISION_DETAILS WHERE hdd_current_status = 'A' ";


            OracleDataReader odrYr = DBconnect.readtable(query);
            while (odrYr.Read())
            {
                DataRow r = dt.NewRow();
                r["Division_No"] = odrYr["hdd_div_code"].ToString();
                r["Division_Name"] = odrYr["hdd_div_desc"].ToString();

                dt.Rows.Add(r);


            }
            odrYr.Close();
            DBconnect.disconnect();

            return dt;
        }
        //form dep
        public DataTable GetDepartments(string divcode)
        {
            DataSource.DAL_DS_Employee_Details ds = new DataSource.DAL_DS_Employee_Details();
            DBconnect.connect();
            DataTable dt = ds.tbl_HRM_DEPARTMENT_DETAILS;

            string query = "SELECT hdd_dep_code,hdd_dep_desc FROM  HRM_DEPARTMENT_DETAILS WHERE hdd_current_status = 'A' AND hdd_div_code = '"+divcode+@"'";


            OracleDataReader odrYr = DBconnect.readtable(query);
            while (odrYr.Read())
            {
                DataRow r = dt.NewRow();
                r["Department_No"] = odrYr["hdd_dep_code"].ToString();
                r["Department_Name"] = odrYr["hdd_dep_desc"].ToString();

                dt.Rows.Add(r);


            }
            odrYr.Close();
            DBconnect.disconnect();

            return dt;
        }
       
        public DataTable GetLocations(string depcode , string divcode)
        {
            DataSource.DAL_DS_Employee_Details ds = new DataSource.DAL_DS_Employee_Details();
            DBconnect.connect();
            DataTable dt = ds.tbl_HRM_LOCATION_DETAILS;

            string query = "SELECT hld_loc_code,hld_loc_desc FROM  HRM_LOCATION_DETAILS WHERE hld_current_status= 'A' AND hld_dep_code = '" + depcode+ @"' AND hld_div_code = '" + divcode + @"'";

            //string query = "SELECT hld_loc_code,hld_loc_desc FROM  HRM_LOCATION_DETAILS WHERE hld_current_status = 'A'"; // old code 
            // SELECT hld_loc_code,hld_loc_desc FROM  HRM_LOCATION_DETAILS WHERE hld_current_status= 'A' AND hld_dep_code = 'SPJ'

            OracleDataReader odrYr = DBconnect.readtable(query);
            while (odrYr.Read())
            {
                DataRow r = dt.NewRow();
                r["Location_No"] = odrYr["hld_loc_code"].ToString();
                r["Location_Name"] = odrYr["hld_loc_desc"].ToString();


                dt.Rows.Add(r);


            }
            odrYr.Close();
            DBconnect.disconnect();

            return dt;

        }

    }
}
