using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{

    public class GradeMaster
    {
        [Key]
        [StringLength(2)]
        public string GradeCode { get; set; }

        [Required]
        [StringLength(20)]
        public string Description { get; set; }

        [Required]
        public int MinSalary { get; set; }

        [Required]
        public int MaxSalary { get; set; }

        // Navigation Property
        public ICollection<Employee> Employees { get; set; }
    }

}
