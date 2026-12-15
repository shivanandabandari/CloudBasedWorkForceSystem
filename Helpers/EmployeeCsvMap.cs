using CsvHelper.Configuration;
using EmployeeManagementSystem.ViewModels;
namespace EmployeeManagementSystem.Helpers
{

    public sealed class EmployeeCsvMap : ClassMap<EmployeeViewModel>
    {
        public EmployeeCsvMap()
        {
            Map(m => m.EmpId).Name("EmpId");
            Map(m => m.FirstName).Name("FirstName");
            Map(m => m.LastName).Name("LastName");
            Map(m => m.DateOfBirth).Name("DateOfBirth");
            Map(m => m.ContactNumber).Name("ContactNumber");
            Map(m => m.DateOfJoining).Name("DateOfJoining");
            Map(m => m.DeptId).Name("DeptId");
            Map(m => m.GradeCode).Name("GradeCode");
            Map(m => m.Designation).Name("Designation");
            Map(m => m.BasicSalary).Name("BasicSalary");
            Map(m => m.Gender).Name("Gender");
            Map(m => m.MaritalStatus).Name("MaritalStatus");
            Map(m => m.HomeAddress).Name("HomeAddress");
        }
    }

}