namespace EmployeeManagementSystem.Models
{
    public class RejectedLogFile
    {
        public string EmpId { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string ContactNumber { get; set; }

        public DateTime DateOfJoining { get; set; }

        public int DeptId { get; set; }

        public string GradeCode { get; set; }

        public string Designation { get; set; }

        public decimal BasicSalary { get; set; }

        public string Gender { get; set; }

        public string MaritalStatus { get; set; }

        public string HomeAddress { get; set; }

        public string ErrorMessage { get; set; }
    }
}
