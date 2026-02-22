using Demo.Bll.DataTransferObjects;
using Demo.Bll.DataTransferObjects.Employees;
using Demo.Bll.Services;
using Demo.DAL.Models;
using Demo.DAL.Models.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Demo.Presentation.Controllers
{
    public class EmployeesController(IEmployeeService employeeService,
        IWebHostEnvironment webHostEnvironment,
        ILogger<EmployeesController> logger,
        IDepartmentService departmentService) 
        : Controller
    {
        private readonly IEmployeeService _employeeService1 = employeeService;
        private readonly IWebHostEnvironment _env = webHostEnvironment;
        private readonly ILogger<EmployeesController> _logger = logger;

        [HttpGet]
        public ActionResult Index(string? SearchValue)
        {
            var employees = _employeeService1.GetAll(SearchValue);
            return View(employees);
        }

        #region Create
        [HttpGet]
        public IActionResult Create([FromServices] IDepartmentService departmentService)
        {
            var departments = departmentService.GetAll();

            var items = new SelectList(departments,
                nameof(DepartmentResponse.Id),
                nameof(DepartmentResponse.Name));
            
            ViewBag.Departments = items;
            return View();
        }

        [HttpPost]
         public IActionResult Create(EmployeeRequest request)
        {
            if(!ModelState.IsValid) return View(request);

            try
            {
                var reslut = _employeeService1.Add(request);
                if(reslut>0) return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty,"Can't Creat Employee");
                return View(request);

            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    ModelState.AddModelError(string.Empty,ex.Message);
                }  
                _logger.LogError(ex.Message); 
            }
            return View(request);

        }
         
        #endregion       
    
        #region Details
        [HttpGet]
        public IActionResult Details(int? id)
        {
            if(!id.HasValue) return BadRequest();
            var employee = _employeeService1.GetById(id.Value);
            if(employee is null) return NotFound();

            return View(employee);
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int? id,[FromServices] IDepartmentService departmentService)
        {
            if(!id.HasValue) return BadRequest();
            var employee = _employeeService1.GetById(id.Value);
            if(employee is null) return NotFound();
            var employeeRequest = new EmployeeUpdateRequest
            {
                Address = employee.Address,
                Age = employee.Age,
                Email = employee.Email,
                EmployeeType = Enum.Parse<EmployeeType>(employee.EmployeeType),
                Gender = Enum.Parse<Gender>(employee.Gender),
                HiringDate = employee.HiringDate,
                Id = employee.Id,
                IsActive = employee.IsActive,
                Name = employee.Name,
                PhoneNumber = employee.PhoneNumber,
                Salary = employee.Salary
            };
             var departments = departmentService.GetAll();

            var items = new SelectList(departments,
                nameof(DepartmentResponse.Id),
                nameof(DepartmentResponse.Name));
            
            ViewBag.Departments = items;
            return View(employeeRequest);
        } 

        [HttpPost]
        public IActionResult Edit([FromRoute]int id,EmployeeUpdateRequest request)
        {
            if(id != request.Id) return BadRequest();
            try
            {
                var reslut = _employeeService1.Update(request);
                if(reslut>0) return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty,"Can't Updat Employee");
                return View(request);

            }
            catch (Exception ex)
            {
                if (_env.IsDevelopment())
                {
                    ModelState.AddModelError(string.Empty,ex.Message);
                }  
                _logger.LogError(ex.Message); 
            }
            return View(request);
        } 
        #endregion
         
        #region Delete
        [HttpGet]
             public IActionResult Delete(int? id)
        {
            if(!id.HasValue) return BadRequest();
            var employee = _employeeService1.GetById(id.Value);
            if(employee is null) return NotFound();

            return View(employee);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int? id)
        {
            if(!id.HasValue) return BadRequest();

            try
            {
                var result =_employeeService1.Delete(id.Value);
                if(result) return RedirectToAction(nameof(Index));
                
            }
            catch (Exception ex)
            {
                
                if (_env.IsProduction())
                {
                   _logger.LogError(string.Empty,ex.Message);
                   ModelState.AddModelError(string.Empty,"Can't Create Employee");

                }  
                // return View(request);
            }
                return RedirectToAction(nameof(Index));
            
        }
        #endregion
    }
}
