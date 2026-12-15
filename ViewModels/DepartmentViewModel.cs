using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementSystem.ViewModels
{
    public class DepartmentViewModel
    {
        public int DeptId { get; set; }
        [Required(ErrorMessage = "Department name is required.")]
        public string DeptName { get; set; }
    }
}
