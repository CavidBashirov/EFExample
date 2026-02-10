
using System.ComponentModel.DataAnnotations;

namespace EFExample.Models
{
    internal class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int? Age { get; set; }
        [MaxLength(100)]
        public string? Email { get; set; }
        public int? DepartmentId { get; set; }
        public Department Department { get; set; }
        public int? CityId { get; set; }
        public City City  { get; set; }
        public ICollection<EmployeePosition> EmployeePositions { get; set; }
    }
}
