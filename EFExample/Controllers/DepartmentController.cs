using EFExample.Models;
using EFExample.Services;
using EFExample.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFExample.Controllers
{
    internal class DepartmentController
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentController()
        {
            _departmentService = new DepartmentService();
        }

        public async Task ExecuteCreate()
        {
            Console.WriteLine("Ad department name");

        Name: string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("FullName can't be empty");
                goto Name;
            }

            if(await _departmentService.ExistAsync(name))
            {
                Console.WriteLine("Department already exist");
                goto Name;
            }

            await _departmentService.CreateAsync(new Department { Name = name});
            Console.WriteLine("Created success");
        }

        public async Task ExecuteGetAll()
        {
            var departments = await _departmentService.GetAllAsync();
            foreach (var dpt in departments)
            {
                List<string> employees = dpt.Employees.Select(m => m.FullName).ToList();
                string? employeeFullNames = employees.Count > 0 ? string.Join(",", employees) : null;
                string department = $"{dpt.Id} {dpt.Name},  Employees :  {employeeFullNames ?? "Notfound"}";
                Console.WriteLine(department);
            }
        }
    }
}
