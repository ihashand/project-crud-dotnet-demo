using CRUDTemp.Data;
using CRUDTemp.Models;
using CRUDTemp.Models.Domein;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRUDTemp.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly CrudDemoDbContext _crudDemoDbContext;

        public EmployeesController(CrudDemoDbContext crudDemoDbContext)
        {
            this._crudDemoDbContext = crudDemoDbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
           var employees = await _crudDemoDbContext.Employees.ToListAsync();
            return View(employees);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddEmployeeViewModel addEmployeeRequest)
        {
            var employee = new Employee()
            {
                Id = Guid.NewGuid(),
                Name = addEmployeeRequest.Name,
                Email = addEmployeeRequest.Email,
                Salary = addEmployeeRequest.Salary,
                Department = addEmployeeRequest.Department,
                Date = addEmployeeRequest.Date,
            };

            await _crudDemoDbContext.Employees.AddAsync(employee);
            await _crudDemoDbContext.SaveChangesAsync();

            return RedirectToAction("Add");
        }

        [HttpGet]
        public async Task<IActionResult> View(Guid id)
        {
            var employee = await _crudDemoDbContext.Employees.FirstOrDefaultAsync(x => x.Id == id);

            if (employee != null)
            {
                var viewModel = new UpdateEmployeeViewModel()
                {
                    Id = Guid.NewGuid(),
                    Name = employee.Name,
                    Email = employee.Email,
                    Salary = employee.Salary,
                    Department = employee.Department,
                    Date = employee.Date,
                };

                return await Task.Run(() => View("View", viewModel));
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> View(UpdateEmployeeViewModel model)
        {
            var employee = await _crudDemoDbContext.Employees.FindAsync(model.Id);
            if (employee != null)
            {

                employee.Name = model.Name;
                employee.Email = model.Email;
                employee.Salary = model.Salary;
                employee.Date = model.Date;
                employee.Department = model.Department;

                await _crudDemoDbContext.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(UpdateEmployeeViewModel model)
        {
            var employee = await _crudDemoDbContext.Employees.FindAsync(model.Id);
            if (employee != null)
            {
                _crudDemoDbContext.Remove(employee);
                await _crudDemoDbContext.SaveChangesAsync();
                return RedirectToAction("Index");

            }
            return RedirectToAction("Index");
        }

    }
}