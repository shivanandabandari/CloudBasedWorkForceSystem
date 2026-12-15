using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.ViewModels
{
    public class Login
    {
        
        [Required]
        public string UserName { set; get; }
        [Required]
        [DataType(DataType.Password)]
        public string UserPassword { set; get; }
        public string UserType { set; get; }
    }
}
