using EFExample.Models;
using EFExample.Services;
using EFExample.Services.Interfaces;

namespace EFExample.Controllers
{
    internal class EmployeeController
    {
        private readonly IEmployeeService _employeeService;
        private readonly IDepartmentService _departmentService;
        private readonly IPositionService _positionService;
        
        public EmployeeController()
        {
            _employeeService = new EmployeeService();
            _departmentService = new DepartmentService();
            _positionService = new PositionService();
        }

        public async Task ExecuteCreate()
        {
            Console.WriteLine("Add department id :");
        DepartmentId: string dptId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(dptId))
            {
                Console.WriteLine("FullName can't be empty");
                goto DepartmentId;
            }

            if (!int.TryParse(dptId, out int departmentId))
            {
                Console.WriteLine("Input format is wrong");
                goto DepartmentId;
            }

            var department = await _departmentService.GetByIdAsync(departmentId);
            if (department is null)
            {
                Console.WriteLine("Department notfound");
                goto DepartmentId;
            }


            Console.WriteLine("Add position id :");
        PositionId: string positionId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(positionId))
            {
                Console.WriteLine("Position id can't be empty");
                goto PositionId;
            }

            if (!int.TryParse(positionId, out int posId))
            {
                Console.WriteLine("Input format is wrong");
                goto PositionId;
            }

            var position = await _positionService.GetByIdAsync(posId);
            if (position is null)
            {
                Console.WriteLine("Position notfound");
                goto PositionId;
            }

            Console.WriteLine("Ad fullname");

        FullNameInput: string fullNameInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(fullNameInput))
            {
                Console.WriteLine("FullName can't be empty");
                goto FullNameInput;
            }

            Console.WriteLine("Add age");

        AgeInput: string ageInput = Console.ReadLine();
            if (!int.TryParse(ageInput,out int age))
            {
                Console.WriteLine("Age can't be empty");
                goto AgeInput;
            }

            Console.WriteLine("Add email:");

        EmailInput: string emailInput = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(emailInput))
            {
                Console.WriteLine("FullName can't be empty");
                goto EmailInput;
            }

            List<EmployeePosition> positions = [];

            var employee = new Employee
            {
                Email = emailInput,
                Age = age,
                FullName = fullNameInput,
                DepartmentId = departmentId
            };

            positions.Add(new EmployeePosition
            {
                Employee = employee,
                PositionId = position.Id
            });

            employee.EmployeePositions = positions;
            await _employeeService.CreateAsync(employee);

        }
        public async Task  ExecuteGetAll()
        {
            var datas = await _employeeService.GetAllAsync();
            foreach (var item in datas)
            {
                string data = $"{item.Id} {item.FullName} {item.Age} {item.Email}, City : {item.City.Name}, Department : {item.Department.Name}, Company : {item.Department.Company.Name}";
                Console.WriteLine(data);
            }
        }

        public async Task ExecuteEdit()
        {
            Console.WriteLine("All employees:");
            var datas = await _employeeService.GetAllAsync();
            foreach (var item in datas)
            {
                string data = $"{item.Id} {item.FullName} {item.Age} {item.Email}";
                Console.WriteLine(data);
            }

        IdInput:
            Console.WriteLine("Enter the ID of the employee you want to edit:");
            string idInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(idInput))
            {
                Console.WriteLine("Can't be empty");
                goto IdInput;
            }

            if (!int.TryParse(idInput, out int id))
            {
                Console.WriteLine("Invalid ID format. Please enter a number.");
                goto IdInput;
            }

        FullName:
            Console.WriteLine($"Editing employee: Enter the new full name (leave blank to keep current):");
            string fullNameInput = Console.ReadLine();

        AgeInput:
            Console.WriteLine($"Enter the new age (leave blank to keep current");
            string ageInput = Console.ReadLine();

            int? ageResult = null;

            if (!string.IsNullOrWhiteSpace(ageInput))
            {
                if (!int.TryParse(ageInput, out int age))
                {
                    Console.WriteLine("Invalid age format. Please enter a valid number.");
                    goto AgeInput;
                }
                ageResult = age;
            }
            

            Email:
            Console.WriteLine($"Enter the new email (leave blank to keep current:");
            string emailInput = Console.ReadLine();

            Employee employee = new Employee
            {
                FullName = fullNameInput.Trim() == "" ? null : fullNameInput,
                Age = ageResult,
                Email = emailInput.Trim() == "" ? null : emailInput
            };

            await _employeeService.Edit(id, employee);

            Console.WriteLine("Employee updated successfully.");
        }

        public async Task AddPosition()
        {
        EmployeeId:
            Console.WriteLine("Enter the ID of the employee: ");
            string employeeId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(employeeId))
            {
                Console.WriteLine("Can't be empty");
                goto EmployeeId;
            }

            if (!int.TryParse(employeeId, out int empId))
            {
                Console.WriteLine("Invalid ID format. Please enter a number.");
                goto EmployeeId;
            }

            Employee employee = await _employeeService.GetByIdAsync(empId);
            if(employee is null)
            {
                Console.WriteLine("Employee notfound");
                goto EmployeeId;
            }


        PositionId:
            Console.WriteLine("Enter the ID of the position: ");
            string positionId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(positionId))
            {
                Console.WriteLine("Can't be empty");
                goto PositionId;
            }

            if (!int.TryParse(positionId, out int posId))
            {
                Console.WriteLine("Invalid ID format. Please enter a number.");
                goto PositionId;
            }

            Position position = await _positionService.GetByIdAsync(posId);

            if(position is null)
            {
                Console.WriteLine("Position notfound");
                goto PositionId;
            }

            if(await _employeeService.CheckPositionAsync(empId, posId))
            {
                Console.WriteLine($"Position : {position.Name} already exist:");
                goto PositionId;
            }

            await _employeeService.AddPositionAsync(empId, posId);
            Console.WriteLine("Added success");
        }

        public async Task RemovePosition()
        {
        EmployeeId:
            Console.WriteLine("Enter the ID of the employee: ");
            string employeeId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(employeeId))
            {
                Console.WriteLine("Can't be empty");
                goto EmployeeId;
            }

            if (!int.TryParse(employeeId, out int empId))
            {
                Console.WriteLine("Invalid ID format. Please enter a number.");
                goto EmployeeId;
            }

            Employee employee = await _employeeService.GetByIdAsync(empId);
            if (employee is null)
            {
                Console.WriteLine("Employee notfound");
                goto EmployeeId;
            }
        PositionId:
            Console.WriteLine("Enter the ID of the position: ");
            string positionId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(positionId))
            {
                Console.WriteLine("Can't be empty");
                goto PositionId;
            }

            if (!int.TryParse(positionId, out int posId))
            {
                Console.WriteLine("Invalid ID format. Please enter a number.");
                goto PositionId;
            }


            Position position = await _positionService.GetByIdAsync(posId);

            if (position is null)
            {
                Console.WriteLine("Position notfound");
                goto PositionId;
            }


            if (!await _employeeService.CheckPositionAsync(empId, posId) || await _employeeService.GetPositionCountAsync(empId) <= 1)
            {
                Console.WriteLine("This position notfound or position count equal 1");
                goto PositionId;
            }

            await _employeeService.RemovePositionAsync(empId, posId);
            Console.WriteLine("Success deleted");

        }

    }
}
