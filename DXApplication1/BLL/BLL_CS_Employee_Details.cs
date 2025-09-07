using DXApplication1.DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DXApplication1.BLL
{
    class BLL_CS_Employee_Details
    {
        DAL_CS_Employee_Details dal = new DAL_CS_Employee_Details();

        public DataTable getEmployeeDetails()
        {
            return dal.Employee_Details();
        }

 // Insert
        public void AddEmployeeDetails(
        string serviceNo, string firstName, string lastName, string address1, string address2, string locationNo, string departmentNo,
        string divisionNo, string city, string reportName, string maritalStatus, string nidNo, string sex, string initials,
        string title, string birthDate, string contactAddress1, string employeeCategory, string workCategory, string firstEmployer
           )

        {

            dal.InsertEmployeeDetails(
                serviceNo, firstName, lastName, address1, address2, locationNo, departmentNo, divisionNo, city,
                reportName, maritalStatus, nidNo, sex, initials, title, birthDate, contactAddress1, employeeCategory, workCategory, firstEmployer

            );
        }

        //update
        public void UpdateEmployeeDetails(

        string serviceNo, string firstName, string lastName, string address1, string address2, string locationNo, string departmentNo,
        string divisionNo, string city, string reportName, string maritalStatus, string nidNo, string sex, string initials,
        string title, string birthDate, string contactAddress1, string employeeCategory, string workCategory, string firstEmployer)
        {
            dal.UpdateEmployeeDetails(

            serviceNo, firstName, lastName, address1, address2, locationNo, departmentNo, divisionNo, city,
            reportName, maritalStatus, nidNo, sex, initials, title, birthDate, contactAddress1, employeeCategory, workCategory, firstEmployer
                  );

        }
        public DataTable GetDivisions()
        {
            return dal.GetDivisions();
        }

        
        public DataTable GetDepartments(string divcode)
        {
            return dal.GetDepartments(divcode);
        }

        public DataTable GetLocations(string depcode, string divcode)
        {
            return dal.GetLocations(depcode,divcode);
        }

        public string GetNextServiceNo()
        {
            return dal.GetNextServiceNo();
        }


    }
}
