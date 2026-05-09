/*using Microsoft.AspNetCore.Mvc;
using Students.Data;
using Students.Models;
using System.Linq;

namespace Students.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DepartmentsController(AppDbContext context)
        {
            _context = context;
        }

        // 🔹 GET: api/departments
        [HttpGet]
        public IActionResult GetAll()
        {
            var departments = _context.Department.ToList();
            return Ok(departments);
        }


        // 🔹 GET: api/departments/1
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var department = _context.Department
                .Where(d => d.DepartmentId == id)
                .Select(d => new
                {
                    d.DepartmentId,
                    d.DepartmentName,
              
                })
                .FirstOrDefault();

            if (department == null)
                return NotFound();

            return Ok(department);
        }

        // 🔹 POST: api/departments
        [HttpPost]
        public IActionResult Add([FromBody] Department model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Department.Add(model);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetAll), new { id = model.DepartmentId }, model);
        }
    }
}*/