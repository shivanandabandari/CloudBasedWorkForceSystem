using CsvHelper;
using System.Globalization;
using CsvHelper.Configuration;
using EmployeeManagementSystem.Data;
using EmployeeManagementSystem.Exceptions;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.ViewModels;
using Microsoft.EntityFrameworkCore;
using EmployeeManagementSystem.Helpers;


namespace EmployeeManagementSystem.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        public int SuccessfulRecords {  get; set; }
        public int FailureRecords { get; set; }

        private readonly AppDbContext _dbContext;
        public EmployeeRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task AddAsync(EmployeeViewModel employee)
        {
            var employees = _dbContext.Employees;

            if (employee.EmpId.Length > 6) throw new InvalidInputException("Employee ID should be less than 6 characters.");

            foreach(var x in employees)
            {
                if(x.EmpId == employee.EmpId)
                {
                    throw new InvalidInputException("Employee ID already exists!");
                }
            }
            
            if (employee.EmpId[0] == '0')
            {
                throw new InvalidInputException("Employee ID cannot start with 0.");
            }

            int age = employee.DateOfJoining.Year - employee.DateOfBirth.Year;
            if (employee.DateOfJoining < employee.DateOfBirth.AddYears(age))
            {
                age -= 1;
            }
            if (age < 18 || age > 58)
            {
                throw new InvalidInputException("Employee Age must be greater than 18 and less than 58.");
            }
            string empGrade = employee.GradeCode;
            if (!(empGrade == "M1" || empGrade == "M2" || empGrade == "M3" || empGrade == "M4" || empGrade == "M5" || empGrade == "M6" || empGrade == "M7"))
            {
                throw new InvalidInputException("Employee Grade must be M1,M2,M3...M7");
            }

            var newEmployee = new Employee()
            {
                EmpId = employee.EmpId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                ContactNumber = employee.ContactNumber,
                DateOfJoining = employee.DateOfJoining,
                DeptId = employee.DeptId,
                Designation = employee.Designation,
                GradeCode = employee.GradeCode,
                BasicSalary = employee.BasicSalary,
                Gender = employee.Gender,
                MaritalStatus = employee.MaritalStatus,
                HomeAddress = employee.HomeAddress
            };

            await _dbContext.Employees.AddAsync(newEmployee);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(string Id)
        {
            Employee employee = await _dbContext.Employees.FindAsync(Id);
            _dbContext.Employees.Remove(employee);
            await _dbContext.SaveChangesAsync();
        }

        public IQueryable<EmployeeViewModel> GetAllAsync()
        {
            var employees = _dbContext.Employees
            .Select(employee => new EmployeeViewModel
            {
                EmpId = employee.EmpId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                ContactNumber = employee.ContactNumber,
                DateOfJoining = employee.DateOfJoining,
                DeptId = employee.DeptId,
                GradeCode = employee.GradeCode,
                Designation = employee.Designation,
                BasicSalary = employee.BasicSalary,
                Gender = employee.Gender,
                MaritalStatus = employee.MaritalStatus,
                HomeAddress = employee.HomeAddress
            });

            return employees;
        }

        public async Task<EmployeeViewModel> GetByIdAsync(string id)
        {
            var employee = await _dbContext.Employees.FindAsync(id);
            var employeeViewModel = new EmployeeViewModel
            {
                EmpId = employee.EmpId,
                FirstName = employee.FirstName,
                LastName = employee.LastName,
                DateOfBirth = employee.DateOfBirth,
                ContactNumber = employee.ContactNumber,
                DateOfJoining = employee.DateOfJoining,
                DeptId = employee.DeptId,
                GradeCode = employee.GradeCode,
                Designation = employee.Designation,
                BasicSalary = employee.BasicSalary,
                Gender = employee.Gender,
                MaritalStatus = employee.MaritalStatus,
                HomeAddress = employee.HomeAddress
            };
            return employeeViewModel;
        }

        public async Task UpdateAsync(EmployeeViewModel employeeUpdated)
        {

            int age = employeeUpdated.DateOfJoining.Year - employeeUpdated.DateOfBirth.Year;
            if (employeeUpdated.DateOfJoining < employeeUpdated.DateOfBirth.AddYears(age))
            {
                age -= 1;
            }
            if (age < 18 || age > 58)
            {
                throw new InvalidInputException("Employee Age must be greater than 18 and less than 58.");
            }
            string empGrade = employeeUpdated.GradeCode;
            if (!(empGrade == "M1" || empGrade == "M2" || empGrade == "M3" || empGrade == "M4" || empGrade == "M5" || empGrade == "M6" || empGrade == "M7"))
            {
                throw new InvalidInputException("Employee Grade must be M1,M2,M3...M7");
            }

            var employee = await _dbContext.Employees.FindAsync(employeeUpdated.EmpId);
            employee.FirstName = employeeUpdated.FirstName;
            employee.LastName = employeeUpdated.LastName;
            employee.DateOfBirth = employeeUpdated.DateOfBirth;
            employee.ContactNumber = employeeUpdated.ContactNumber;
            employee.DateOfJoining = employeeUpdated.DateOfJoining;
            employee.Gender = employeeUpdated.Gender;
            employee.MaritalStatus = employeeUpdated.MaritalStatus;
            employee.HomeAddress = employeeUpdated.HomeAddress;
            employee.GradeCode = employeeUpdated.GradeCode;
            employee.DeptId = employeeUpdated.DeptId;
            employee.BasicSalary = employeeUpdated.BasicSalary;
            employee.Designation = employeeUpdated.Designation;

            _dbContext.Employees.Update(employee);
            await _dbContext.SaveChangesAsync();
        }
        public async Task<List<Department>> GetAllDepartments()
        {
            return await _dbContext.Departments.ToListAsync();
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new InvalidFileException("Invalid file");
            }
            if (!file.FileName.EndsWith(".csv"))
            {
                throw new InvalidFileException("Only CSV Files allowed");
            }

            using var stream = new StreamReader(file.OpenReadStream());
            var config = new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                MissingFieldFound = null,
                HeaderValidated = null
            };

            using var csv = new CsvReader(stream, CultureInfo.InvariantCulture);
            csv.Context.RegisterClassMap<EmployeeCsvMap>();

            csv.Context.TypeConverterOptionsCache
                .GetOptions<DateTime>()
                .Formats = new[] { "dd-MM-yyyy" };

            var records = csv.GetRecords<EmployeeViewModel>().ToList();
            var rejectedrecords = new List<RejectedLogFile>();
            int successfulrecords = 0;
            int failedRecords = 0;

            foreach (var employee in records)
            {
                string errorMessage = "";
                if (string.IsNullOrWhiteSpace(employee.EmpId))
                {
                    errorMessage = "Employee ID is required";
                }

                else if (employee.EmpId.Length > 6)
                {
                    errorMessage = "Employee ID should be less than 6 characters";
                }

                else if (employee.EmpId[0] == '0')
                {
                    errorMessage = "Employee ID cannot start with 0";
                }

                // First Name validation
                else if (string.IsNullOrWhiteSpace(employee.FirstName))
                {
                    errorMessage = "First Name is required";
                }

                // Last Name validation
                else if (string.IsNullOrWhiteSpace(employee.LastName))
                {
                    errorMessage = "Last Name is required";
                }

                // Contact Number validation
                else if (string.IsNullOrWhiteSpace(employee.ContactNumber))
                {
                    errorMessage = "Contact Number is required";
                }

                else if (employee.ContactNumber.Length > 10)
                {
                    errorMessage = "Contact Number should not exceed 15 digits";
                }

                // Date validation
                else if (employee.DateOfJoining <= employee.DateOfBirth)
                {
                    errorMessage = "Date Of Joining should be greater than Date Of Birth";
                }

                else
                {
                    int age = employee.DateOfJoining.Year - employee.DateOfBirth.Year;

                    if (employee.DateOfJoining < employee.DateOfBirth.AddYears(age))
                    {
                        age--;
                    }

                    if (age < 18 || age > 58)
                    {
                        errorMessage = "Employee age should be between 18 and 58";
                    }
                }

                if (errorMessage == "")
                {
                    bool departmentExists =
                        await _dbContext.Departments
                            .AnyAsync(d => d.DeptId == employee.DeptId);

                    if (!departmentExists)
                    {
                        errorMessage = "Department ID does not exist";
                    }
                }

                // Grade validation
                if (errorMessage == "" &&
                    !(employee.GradeCode == "M1" ||
                      employee.GradeCode == "M2" ||
                      employee.GradeCode == "M3" ||
                      employee.GradeCode == "M4" ||
                      employee.GradeCode == "M5" ||
                      employee.GradeCode == "M6" ||
                      employee.GradeCode == "M7"))
                {
                    errorMessage = "Invalid Grade Code";
                }

                // Gender validation
                if (errorMessage == "" &&
                    !(employee.Gender == "M" ||
                      employee.Gender == "F"))
                {
                    errorMessage = "Gender should be M or F";
                }

                // Marital Status validation
                if (errorMessage == "" &&
                    employee.MaritalStatus.Length != 1)
                {
                    errorMessage = "Marital Status should contain single character";
                }

                // Salary validation
                if (errorMessage == "" &&
                    employee.BasicSalary <= 0)
                {
                    errorMessage = "Basic Salary should be greater than 0";
                }

                // Designation validation
                if (errorMessage == "" &&
                    string.IsNullOrWhiteSpace(employee.Designation))
                {
                    errorMessage = "Designation is required";
                }

                // Home Address validation
                if (errorMessage == "" &&
                    string.IsNullOrWhiteSpace(employee.HomeAddress))
                {
                    errorMessage = "Home Address is required";
                }

                if (errorMessage == "")
                {
                    var newEmployee = new Employee
                    {
                        EmpId = employee.EmpId,
                        FirstName = employee.FirstName,
                        LastName = employee.LastName,
                        DateOfBirth = employee.DateOfBirth,
                        ContactNumber = employee.ContactNumber,
                        DateOfJoining = employee.DateOfJoining,
                        DeptId = employee.DeptId,
                        GradeCode = employee.GradeCode,
                        Designation = employee.Designation,
                        BasicSalary = employee.BasicSalary,
                        Gender = employee.Gender,
                        MaritalStatus = employee.MaritalStatus,
                        HomeAddress = employee.HomeAddress
                    };

                    _dbContext.Employees.Add(newEmployee);
                    successfulrecords++;
                }

                else
                {
                    rejectedrecords.Add(new RejectedLogFile
                    {
                        EmpId = employee.EmpId,
                        FirstName = employee.FirstName,
                        LastName = employee.LastName,
                        DateOfBirth = employee.DateOfBirth,
                        ContactNumber = employee.ContactNumber,
                        DateOfJoining = employee.DateOfJoining,
                        DeptId = employee.DeptId,
                        GradeCode = employee.GradeCode,
                        Designation = employee.Designation,
                        BasicSalary = employee.BasicSalary,
                        Gender = employee.Gender,
                        MaritalStatus = employee.MaritalStatus,
                        HomeAddress = employee.HomeAddress,
                        ErrorMessage = errorMessage
                    });
                    failedRecords++;
                }
            }

            await _dbContext.SaveChangesAsync();
            SuccessfulRecords = successfulrecords;
            FailureRecords = failedRecords;

            if (rejectedrecords.Any())
            {
                using var writer = new StreamWriter("RejectedEmployees.csv");

                writer.WriteLine(
                    "EmpId,FirstName,LastName,DateOfBirth,ContactNumber,DateOfJoining,DeptId,GradeCode,Designation,BasicSalary,Gender,MaritalStatus,HomeAddress,ErrorMessage"
                );

                foreach (var rejected in rejectedrecords)
                {
                    writer.WriteLine(
                        $"{rejected.EmpId}," +
                        $"{rejected.FirstName}," +
                        $"{rejected.LastName}," +
                        $"{rejected.DateOfBirth}," +
                        $"{rejected.ContactNumber}," +
                        $"{rejected.DateOfJoining}," +
                        $"{rejected.DeptId}," +
                        $"{rejected.GradeCode}," +
                        $"{rejected.Designation}," +
                        $"{rejected.BasicSalary}," +
                        $"{rejected.Gender}," +
                        $"{rejected.MaritalStatus}," +
                        $"{rejected.HomeAddress}," +
                        $"{rejected.ErrorMessage}"
                    );
                }

                return "RejectedEmployees.csv";
            }
            return "";
        }
        public async Task<List<EmployeeViewModel>> DownloadAsync(string searchString, string sortOrder)
        {
            var employees = _dbContext.Employees.AsQueryable();

            // Filter
            if (!string.IsNullOrEmpty(searchString))
            {
                if (searchString.Equals("Male", StringComparison.OrdinalIgnoreCase))
                {
                    employees = employees.Where(e => e.Gender == "M");
                }
                else if (searchString.Equals("Female", StringComparison.OrdinalIgnoreCase))
                {
                    employees = employees.Where(e => e.Gender == "F");
                }
                else if (searchString.Equals("Married", StringComparison.OrdinalIgnoreCase))
                {
                    employees = employees.Where(e => e.MaritalStatus == "M");
                }
                else if (searchString.Equals("Single", StringComparison.OrdinalIgnoreCase))
                {
                    employees = employees.Where(e => e.MaritalStatus == "S");
                }
                else
                {
                    employees = employees.Where(e =>
                        e.FirstName.Contains(searchString) ||
                        e.LastName.Contains(searchString) ||
                        e.DeptId.ToString().Contains(searchString) ||
                        e.GradeCode.Contains(searchString) ||
                        e.EmpId.ToString().Contains(searchString)
                    );
                }
            }

            // Sorting
            employees = sortOrder switch
            {
                "name_desc" => employees.OrderByDescending(e => e.FirstName),
                "dob" => employees.OrderBy(e => e.DateOfBirth),
                "dob_desc" => employees.OrderByDescending(e => e.DateOfBirth),
                _ => employees.OrderBy(e => e.FirstName)
            };

            // Mapping
            return await employees.Select(e => new EmployeeViewModel
            {
                EmpId = e.EmpId,
                FirstName = e.FirstName,
                LastName = e.LastName,
                DateOfBirth = e.DateOfBirth,
                DateOfJoining = e.DateOfJoining,
                Gender = e.Gender,
                MaritalStatus = e.MaritalStatus,
                BasicSalary = e.BasicSalary,
                Designation = e.Designation,
                GradeCode = e.GradeCode,
                DeptId = e.DeptId
            }).ToListAsync();
        }
    }
}
