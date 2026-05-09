using System.ComponentModel.DataAnnotations.Schema;

namespace Students.Models
{
    public class Department
    {

        
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        // Navigation (1 Department → many Students)

    }
}
