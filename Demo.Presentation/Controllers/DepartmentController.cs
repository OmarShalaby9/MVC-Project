using Demo.Bll.DataTransferObjects;
using Demo.Bll.Services;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Presentation.Controllers
{
    public class DepartmentController(IDepartmentService departmentService,
        IWebHostEnvironment webHostEnvironment, ILogger<DepartmentController> logger) 
        : Controller
    {
        private readonly IDepartmentService _departmentService = departmentService;
        private readonly IWebHostEnvironment _env = webHostEnvironment;
        private readonly ILogger<DepartmentController> _logger = logger;

        [HttpGet]
        public ActionResult Index()
        {
            var departments = _departmentService.GetAll().ToList();
            return View(departments);
        }

        #region Create
         [HttpGet]
         public IActionResult Create() => View();
         [HttpPost]
         [ValidateAntiForgeryToken]
         public IActionResult Create(DepartmentRequest request)
        {
            if(!ModelState.IsValid) return View(request);

            try
            {
                var reslut = _departmentService.Add(request);
                if(reslut>0) return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty,"Can't Creat Department");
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
            var department = _departmentService.GetById(id.Value);
            if(department is null) return NotFound();

            return View(department);
        }
        #endregion

        #region Edit
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if(!id.HasValue) return BadRequest();
            var department = _departmentService.GetById(id.Value);
            if(department is null) return NotFound();
            return View(department.ToUpdateRequest());
        } 

        [HttpPost]
        public IActionResult Edit([FromRoute]int id,DepartmentUpdateRequest request)
        {
            if(id != request.Id) return BadRequest();
            try
            {
                var reslut = _departmentService.Update(request);
                if(reslut>0) return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty,"Can't Updat Department");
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
            var department = _departmentService.GetById(id.Value);
            if(department is null) return NotFound();

            return View(department);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult ConfirmDelete(int? id)
        {
            if(!id.HasValue) return BadRequest();

            try
            {
                var result =_departmentService.Delete(id.Value);
                if(result) return RedirectToAction(nameof(Index));
                
            }
            catch (Exception ex)
            {
                
                if (_env.IsProduction())
                {
                   _logger.LogError(string.Empty,ex.Message);
                ModelState.AddModelError(string.Empty,"Can't Create Departmet");

                }  
                // return View(request);
            }
                return RedirectToAction(nameof(Index));
            
        }
        #endregion
    }
}
