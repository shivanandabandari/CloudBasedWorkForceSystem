using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{

    public class Employee
    {
        [Key]
        [StringLength(6)]
        public string EmpId { get; set; }

        [Required]
        [StringLength(25)]
        public string FirstName { get; set; }

        [StringLength(25)]
        public string LastName { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime DateOfJoining { get; set; }

        [Required]
        public int DeptId { get; set; }

        [ForeignKey("DeptId")]
        public Department Department { get; set; }

        [Required]
        [StringLength(2)]
        public string GradeCode { get; set; }

        [ForeignKey("GradeCode")]
        public GradeMaster GradeMaster { get; set; }

        [StringLength(50)]
        public string Designation { get; set; }

        [Required]
        public int BasicSalary { get; set; }

        [Required]
        [StringLength(1)]
        public string Gender { get; set; }

        [Required]
        [StringLength(1)]
        public string MaritalStatus { get; set; }

        [StringLength(100)]
        public string HomeAddress { get; set; }

        [StringLength(15)]
        public string ContactNumber { get; set; }
    }

}
