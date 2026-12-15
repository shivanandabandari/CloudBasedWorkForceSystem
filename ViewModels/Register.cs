using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace EmployeeManagementSystem.ViewModels
{
    public class Register
    {
        public string UserName { get; set; }
        public string UserPassword { get; set; }

        [ValidateNever]
        public string UserType { get; set; } = "User";
    }
}
