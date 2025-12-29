using System.Collections.Generic;
using Employee_Management_System.Interfaces;
using Employee_Management_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace Employee_Management_System.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeService _service;

        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var employees = await _service.GetAllAsync();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var emp = new Employee();
            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee emp)
        {
            if (!ModelState.IsValid)
                return View(emp);

            if (emp.Salary <= 0)
                ModelState.AddModelError("Salary", "Salary must be greater than 0");

            if (!ModelState.IsValid)
                return View(emp);

            try
            {
                await _service.AddAsync(emp);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error saving employee: " + ex.Message);
                return View(emp);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var emp = await _service.GetByIdAsync(id);
            if (emp == null) return NotFound();

            return View(emp);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Employee emp)
        {
            if (!ModelState.IsValid)
                return View(emp);

            if (emp.Salary <= 0)
                ModelState.AddModelError("Salary", "Salary must be greater than 0");

            if (!ModelState.IsValid)
                return View(emp);

            try
            {
                await _service.UpdateAsync(emp);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Error updating employee: " + ex.Message);
                return View(emp);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

