namespace EFExample.Models
{
    internal class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int MyProperty { get; set; }
        public ICollection<Department> Departments { get; set; }
    }
}
