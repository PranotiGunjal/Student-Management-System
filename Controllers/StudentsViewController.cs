using Microsoft.AspNetCore.Mvc;
using Students.Data;
using Students.Models;
using System.Linq;

namespace Students.Controllers
{
    public class StudentsViewController : Controller
    {
        private readonly AppDbContext _context;

        public StudentsViewController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var students = _context.Student.ToList();

            return View(students);
        }
    }
}