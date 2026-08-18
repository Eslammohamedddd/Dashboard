using Dashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;

namespace Dashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _Context;
        private readonly UserManager<ApplicationUser> usermanager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public HomeController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _Context = context;
            usermanager = userManager;
            this.signInManager = signInManager;
        }

        // =========================
        // Login - GET
        // =========================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // =========================
        // Login - POST
        // =========================

        [HttpPost]
        public async Task<IActionResult> SaveLoginData(
            string Email,
            string Password)
        {
            if (string.IsNullOrEmpty(Email) ||
                string.IsNullOrEmpty(Password))
            {
                ModelState.AddModelError(
                    "",
                    "Email and Password are required."
                );

                return View("Login");
            }

            var user = await usermanager.FindByEmailAsync(Email);

            if (user == null)
            {
                ModelState.AddModelError(
                    "",
                    "Invalid Email or Password."
                );

                return View("Login");
            }

            var result = await signInManager.PasswordSignInAsync(
                user.UserName,
                Password,
                false,
                false
            );

            if (result.Succeeded)
            {
                return RedirectToAction("Index");
            }

            ModelState.AddModelError(
                "",
                "Invalid Email or Password."
            );

            return View("Login");
        }

        // =========================
        // Register - GET
        // =========================

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // =========================
        // Register - POST
        // =========================

        [HttpPost]
        public async Task<IActionResult> SaveRegisterData(
            RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                Name = model.Name,
                Address = model.Address,
                NationalId = model.NationalId
            };

            var result = await usermanager.CreateAsync(
                user,
                model.Password
            );

            if (result.Succeeded)
            {
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(
                    "",
                    error.Description
                );
            }

            return View("Register", model);
        }

        // =========================
        // Index - Display All
        // =========================

        [HttpGet]
        public IActionResult Index()
        {
            List<Employee> employees = _Context.Employees
                .Include(e => e.Department)
                .ToList();

            return View(employees);
        }

        // =========================
        // Create - GET
        // =========================
     
        [HttpGet]
        [Authorize]
        public IActionResult Create()
        {
            ViewBag.Departments = new SelectList(
                _Context.Departments.ToList(),
                "Id",
                "DeptName"
            );

            return View();
        }

        // =========================
        // Create - POST
        // =========================

        [HttpPost]
        public IActionResult Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _Context.Employees.Add(employee);
                _Context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Departments = new SelectList(
                _Context.Departments.ToList(),
                "Id",
                "DeptName",
                employee.Departmentid
            );

            return View(employee);
        }

        // =========================
        // Edit - GET
        // =========================

        [HttpGet]
        [Authorize]
        public IActionResult Edit(int id)
        {
            Employee employee = _Context.Employees
                .FirstOrDefault(x => x.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            ViewBag.Department = new SelectList(
                _Context.Departments.ToList(),
                "Id",
                "DeptName",
                employee.Departmentid
            );

            return View(employee);
        }

        // =========================
        // Edit - POST
        // =========================

        [HttpPost]
        public IActionResult SaveData(Employee employee)
        {
            if (ModelState.IsValid)
            {
                Employee emp = _Context.Employees
                    .FirstOrDefault(x => x.Id == employee.Id);

                if (emp == null)
                {
                    return NotFound();
                }

                emp.EmpName = employee.EmpName;
                emp.Salary = employee.Salary;
                emp.CreatedDate = employee.CreatedDate;
                emp.JobTitle = employee.JobTitle;
                emp.Departmentid = employee.Departmentid;

                _Context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Department = new SelectList(
                _Context.Departments.ToList(),
                "Id",
                "DeptName",
                employee.Departmentid
            );

            return View("Edit", employee);
        }

        // =========================
        // Delete - POST
        // =========================

        [HttpPost]
        [Authorize]
        public IActionResult Delete(int id)
        {
            Employee employee = _Context.Employees
                .FirstOrDefault(x => x.Id == id);

            if (employee == null)
            {
                return NotFound();
            }

            _Context.Employees.Remove(employee);
            _Context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}