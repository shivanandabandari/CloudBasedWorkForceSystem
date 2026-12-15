using EmployeeManagementSystem.Models;
using Microsoft.AspNetCore.Identity;

namespace EmployeeManagementSystem.Helpers
{
    public class PasswordHelper
    {
        private PasswordHasher<UserMaster> _hasher = new PasswordHasher<UserMaster>();
        public static string HashPassword(UserMaster user, string password)
        {
            var hasher = new PasswordHasher<UserMaster>();
            return hasher.HashPassword(user, password);
        }
        public bool VerifyPassword(UserMaster user, string enteredPassword)
        {
            var result = _hasher.VerifyHashedPassword(user, user.UserPassword, enteredPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}
