using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Models
{

    public class UserMaster
    {
        [Key]
        [StringLength(6)]
        public string UserId { get; set; }

        [Required]
        [MinLength(8)]
        [StringLength(15)]
        public string UserName { get; set; }

        [Required]
        //[StringLength(50)]
        public string UserPassword { get; set; }

        [Required]
        public string UserType { get; set; } // Admin, User
    }

}
