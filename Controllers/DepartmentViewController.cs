using Microsoft.AspNetCore.Mvc;
using Students.Data;
using System.Linq;

public class DepartmentViewController : Controller
{
    private readonly AppDbContext _context;

    public DepartmentViewController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var departments = _context.Department.ToList(); // 🔥 get data
        return View(departments); // 🔥 send to view
    }
}