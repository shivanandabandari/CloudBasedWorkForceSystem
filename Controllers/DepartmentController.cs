using EmployeeManagementSystem.Exceptions;
using EmployeeManagementSystem.Repositories;
using EmployeeManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementSystem.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IDepartmentRepository _departmentRepository;
        public DepartmentController(IDepartmentRepository departmentRepository)
        {
            _departmentRepository = departmentRepository;
        }
        public async Task<IActionResult> Index()
        {
            //Fetch the data from database
            var departments = await _departmentRepository.GetAllAsync();
            return View(departments);
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(DepartmentViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model); // Return to the form with validation errors
            }          
            try
            {
                await _departmentRepository.AddAsync(model);
                TempData["SuccessMessage"] = "Department Details Added successfully!";
                return RedirectToAction("Index", "Department");
            }
            catch(InvalidInputException ex)
            {
                ViewBag.ErrorMessage = ex.Message;
                return View(model);
            }
        }

        //GET: /Department/Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var department = await _departmentRepository.GetByIdAsync(id);
            return View(department);
        }

        //POST: /Department/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(DepartmentViewModel department)
        {

            if (ModelState.IsValid)
            {
                await _departmentRepository.UpdateAsync(department);

                TempData["SuccessMessage"] = "Department Details Edited successfully!";
                // Redirect to List all department page
                return RedirectToAction("Index", "Department");
            }

            // If the model is not valid, return the view with the validation errors
            return View(department);
        }

        //GET: /Department/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            //Delete the data from database
            await _departmentRepository.DeleteAsync(id);

            // Redirect to List all department page
            return RedirectToAction("Index", "Department");
        }
    }
}
