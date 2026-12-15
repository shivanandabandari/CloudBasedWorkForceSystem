using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Exceptions;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementSystem.Repositories
{
    public class DepartmentRepository : IDepartmentRepository
    {
        private readonly AppDbContext _dbContext;

        //Dependency Injection
        public DepartmentRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DepartmentViewModel> GetByIdAsync(int id)
        {
            var department = await _dbContext.Departments.FindAsync(id);
            var departmentViewModel = new DepartmentViewModel
            {
                DeptId = department.DeptId,
                DeptName = department.DeptName
            };
            return departmentViewModel;
        }

        public async Task<List<DepartmentViewModel>> GetAllAsync()
        {
            var departments = await _dbContext.Departments.ToListAsync();
            List<DepartmentViewModel> departmentViewModels = new List<DepartmentViewModel>();
            foreach (var department in departments)
            {
                var departmentViewModel = new DepartmentViewModel
                {
                    DeptId = department.DeptId,
                    DeptName = department.DeptName
                };

                departmentViewModels.Add(departmentViewModel);
            }

            return departmentViewModels;

        }

        public async Task AddAsync(DepartmentViewModel department)
        {
            var departements = _dbContext.Departments;

            foreach (var x in departements)
            {
                if (x.DeptId == department.DeptId)
                {
                    throw new InvalidInputException("Department ID already exists!");
                }
            }
            if (department.DeptId.ToString()[0] == '0') throw new InvalidInputException("Department Id cannot start with 0.");
            var newDepartment = new Department()
            {
                DeptId = department.DeptId,
                DeptName = department.DeptName
            };
            await _dbContext.Departments.AddAsync(newDepartment);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(DepartmentViewModel departmentUpdated)
        {
            var department = await _dbContext.Departments.FindAsync(departmentUpdated.DeptId);
            department.DeptName = departmentUpdated.DeptName;

            _dbContext.Departments.Update(department);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int Id)
        {
            Department department = await _dbContext.Departments.FindAsync(Id);
            _dbContext.Departments.Remove(department);
            await _dbContext.SaveChangesAsync();
        }
    }
}
