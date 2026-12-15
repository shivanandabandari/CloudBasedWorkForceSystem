using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;

namespace EmployeeManagementSystem.Repositories
{
    public interface IEmployeeRepository
    {
        public int SuccessfulRecords {  get; set; }
        public int FailureRecords { get; set; }
        Task<EmployeeViewModel> GetByIdAsync(string id);
        IQueryable<EmployeeViewModel> GetAllAsync();
        Task AddAsync(EmployeeViewModel employee);
        Task UpdateAsync(EmployeeViewModel employee);
        Task DeleteAsync(string id);

        Task<List<Department>> GetAllDepartments();
        Task<string> UploadFileAsync(IFormFile file);
        Task<List<EmployeeViewModel>> DownloadAsync(string searchString, string sortOrder);
    }
}
