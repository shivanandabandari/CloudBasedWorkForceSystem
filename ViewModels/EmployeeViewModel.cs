using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementSystem.ViewModels
{
    public class EmployeeViewModel
    {
        public EmployeeViewModel()
        {

        }
        public string EmpId { get; set; }

        [Required(ErrorMessage = "First name is required.")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters.")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last name is required.")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters.")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Date of birth is required.")]
        [Display(Name = "Date of Birth")]
        [Column(TypeName = "date")]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required(ErrorMessage = "Date of joining is required.")]
        [Display(Name = "Date of Joining")]
        [Column(TypeName = "date")]
        [DataType(DataType.Date)]
        public DateTime DateOfJoining { get; set; }

        [Required(ErrorMessage = "Designation is required.")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Display(Name = "Basic Salary")]
        public int BasicSalary { get; set; }

        [Required(ErrorMessage = "Maritial Status is required.")]
        [Display(Name = "Status M/F")]
        public string MaritalStatus { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; }

        

        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number.")]
        public string ContactNumber { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        public string HomeAddress { get; set; }


        //Relationship with Department

        [ForeignKey("Department")]
        public int DeptId { get; set; } //Foreign Key
        public Department? Department { get; set; } //Reference navigation property
        //[ValidateNever]
        [ForeignKey("GradeCode")]
        public string GradeCode { get; set; }
        public GradeMaster? GradeMaster { get; set; }

        //public List<SelectListItem> Departments { get; set; } = new();
        //public List<SelectListItem> Grades { get; set; } = new();
        public IFormFile? File { get; set; }

    }
}
