using System.Text;
using EmployeeManagementSystem.Exceptions;
using EmployeeManagementSystem.Models;
using EmployeeManagementSystem.Repositories;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EmployeeManagementSystem.Controllers
{
    [Authorize]
    public class EmployeeController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;

        //Dependency injection
        public EmployeeController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<IActionResult> Index(string searchString, string sortOrder, int pageNumber, string currentFilter)
        {
            ViewData["CurrentSort"] = sortOrder;
            //Sorting
            ViewData["NameSortParam"] = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["DateOfBirthSortParm"] = sortOrder == "date_asc" ? "date_desc" : "date_asc";
            if (searchString != null)
            {
                pageNumber = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            ViewData["CurrentFilter"] = searchString;

            var employees = _employeeRepository.GetAllAsync();

            // Search functionality
            if (!string.IsNullOrEmpty(searchString))
            {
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
            }

            switch (sortOrder)
            {
                case "name_desc":
                    employees = employees.OrderByDescending(e => e.FirstName);
                    break;

                case "date_asc":
                    employees = employees.OrderBy(s => s.DateOfBirth);
                    break;
                case "date_desc":
                    employees = employees.OrderByDescending(s => s.DateOfBirth);
                    break;

                default:
                    employees = employees.OrderBy(e => e.FirstName);
                    break;
            }

            // Ensure pageNumber is at least 1
            if (pageNumber < 1)
            {
                pageNumber = 1;
            }

            int pageSize = 10;
            return View(await PaginatedList<EmployeeViewModel>.CreateAsync(employees, pageNumber, pageSize));

        }


        //GET: Employee/Add
        [HttpGet]
        public async Task<IActionResult> Add()
        {
            var departments = await _employeeRepository.GetAllDepartments();
           
            ViewBag.Departments = new SelectList(departments, "DeptId", "DeptName");

            return View();
        }

        //POST: Employee/Add
        [HttpPost]
        public async Task<IActionResult> Add(EmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var departments = await _employeeRepository.GetAllDepartments();

                ViewBag.Departments = new SelectList(departments, "DeptId", "DeptName");
                return View(model); // Return to the form with validation errors
            }
            // Save the employee to the database
            try
            {
                await _employeeRepository.AddAsync(model);
                TempData["SuccessMessage"] = "Employee Details Added successfully!";
                // Redirect to List all department page
                return RedirectToAction("Index", "Employee");
            }
            catch(InvalidInputException ex)
            {
                var departments = await _employeeRepository.GetAllDepartments();

                ViewBag.Departments = new SelectList(departments, "DeptId", "DeptName");
                ViewBag.ErrorMessage = ex.Message;
                return View(model);
            }
        }


        //GET: Employee/Edit
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            //Fetch department details
            var departments = await _employeeRepository.GetAllDepartments();
            ViewBag.Departments = new SelectList(departments, "DeptId", "DeptName");

            //Fetch the employee details
            var employee = await _employeeRepository.GetByIdAsync(id);
            return View(employee);
        }

        //POST: Employee/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(EmployeeViewModel employee)
        {

            if (!ModelState.IsValid)
            {
                var departments = await _employeeRepository.GetAllDepartments();
                ViewBag.Departments = new SelectList(departments, "DeptId", "DeptName");
                return View(employee); // Return to the form with validation errors
            }
            //Update the database with modified details
            try
            {
                await _employeeRepository.UpdateAsync(employee);
                TempData["SuccessMessage"] = "Employee Details Edited successfully!";
                // Redirect to List all department page
                return RedirectToAction("Index", "Employee");
            }
            catch(InvalidInputException ex)
            {
                var departments = await _employeeRepository.GetAllDepartments();
                ViewBag.Departments = new SelectList(departments, "DeptId", "DeptName");
                ViewBag.Error = ex.Message;
                return View(employee);
            }
        }

        //GET: /Department/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(string id)
        {
            //Delete the data from database
            await _employeeRepository.DeleteAsync(id);
            // Redirect to List all department page
            return RedirectToAction("Index", "Employee");
        }

        public IActionResult Upload()
        {
            if (HttpContext.Session.GetString("UserType") != ("Admin"))
            {
                return Unauthorized();
            }
            return View(new EmployeeViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Upload(EmployeeViewModel vm)
        {
            if (HttpContext.Session.GetString("UserType") != ("Admin"))
            {
                return Unauthorized();
            }
            try
            {
                var rejectedFilePath = await _employeeRepository.UploadFileAsync(vm.File);
                //TempData["Successful Records are"] = _employeeRepository.SuccessfulRecords;
                //TempData["FailureRecords are"] = _employeeRepository.FailureRecords;

                ViewBag.Message = $"File Uploaded Successfully!\nTotal successful records are {_employeeRepository.SuccessfulRecords}.\nTotal failure records are {_employeeRepository.FailureRecords}.";

                if (!string.IsNullOrEmpty(rejectedFilePath))
                {
                    //byte[] bytes = System.IO.File.ReadAllBytes(rejectedFilePath);

                    //return File(
                    //    bytes,
                    //    "text/csv",
                    //    "RejectedEmployees.csv"
                    //);

                    TempData["RejectedFilePath"] = rejectedFilePath;
                    ViewBag.ShowDownloadButton = true;
                }
                //TempData["SuccessMessage"] = "File Uploaded Successfully!";
                return View(vm);
            }
            catch (InvalidFileException e)
            {
                ViewBag.ErrorMessage = e.Message;
                return View(vm);
            }

        }

        public IActionResult DownloadRejectedFile()
        {
            var path = TempData.Peek("RejectedFilePath")?.ToString();
            if (string.IsNullOrEmpty(path)) return Content("File path not found");
            byte[] bytes = System.IO.File.ReadAllBytes(path);
            return File(bytes, "text/csv", "RejectedEmployees.csv");
        }
        [HttpGet]
        public async Task<IActionResult> Download(string currentFilter, string sortOrder)
        {
            var employees = await _employeeRepository.DownloadAsync(currentFilter, sortOrder);

            var sb = new StringBuilder();

            // CSV header
            sb.AppendLine("EmpId,FirstName,LastName,DOB,DOJ,Gender,MaritalStatus,Salary,Designation,Grade,Dept");

            foreach (var e in employees)
            {
                sb.AppendLine($"{e.EmpId},{e.FirstName},{e.LastName},{e.DateOfBirth:yyyy-MM-dd},{e.DateOfJoining:yyyy-MM-dd}," +
                              $"{(e.Gender == "M" ? "Male" : "Female")}," +
                              $"{(e.MaritalStatus == "M" ? "Married" : "Single")}," +
                              $"{e.BasicSalary},{e.Designation},{e.GradeCode},{e.DeptId}");
            }

            return File(Encoding.UTF8.GetBytes(sb.ToString()),
                        "text/csv",
                        "Employees.csv");
        }
    }
}
