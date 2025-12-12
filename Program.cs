using System.Net;
using System;
using System.Collections.Generic;

namespace EmployeeManagement
{
    // ------------------------------
    // Interface (Service Layer)
    // ------------------------------
    public interface IEmployeeService
    {
        void AddEmployee(Employee emp);
        void ShowAllEmployees();
        Employee GetEmployeeById(int id);
    }

    // ------------------------------
    // Repository Pattern
    // ------------------------------
    public class EmployeeService : IEmployeeService
    {
        private readonly List<Employee> employees = new List<Employee>();

        public void AddEmployee(Employee emp)
        {
            employees.Add(emp);
            Console.WriteLine("Employee added successfully!\n");
        }

        public void ShowAllEmployees()
        {
            Console.WriteLine("\n---- All Employees ----");
            foreach (var emp in employees)
            {
                Console.WriteLine($"ID: {emp.Id}, Name: {emp.Name}, Salary: {emp.CalculateSalary()}");
            }
            Console.WriteLine();
        }

        public Employee GetEmployeeById(int id)
        {
            return employees.Find(e => e.Id == id);
        }
    }

    // ------------------------------
    // Console Application (UI Layer)
    // ------------------------------
    class Program
    {
        private static readonly IEmployeeService employeeService = new EmployeeService();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("===== Employee Management =====");
                Console.WriteLine("1. Add Full-Time Employee");
                Console.WriteLine("2. Add Part-Time Employee");
                Console.WriteLine("3. View All Employees");
                Console.WriteLine("4. Exit");
                Console.Write("Choose option: ");

                int choice = int.Parse(Console.ReadLine());
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        AddFullTimeEmployee();
                        break;

                    case 2:
                        AddPartTimeEmployee();
                        break;

                    case 3:
                        employeeService.ShowAllEmployees();
                        break;

                    case 4:
                        return;

                    default:
                        Console.WriteLine("Invalid choice!\n");
                        break;
                }
            }
        }

        static void AddFullTimeEmployee()
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Monthly Salary: ");
            decimal salary = decimal.Parse(Console.ReadLine());

            var emp = new FullTimeEmployee(id, name, salary);
            employeeService.AddEmployee(emp);
        }

        static void AddPartTimeEmployee()
        {
            Console.Write("Enter ID: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Hours Worked: ");
            int hours = int.Parse(Console.ReadLine());

            Console.Write("Enter Rate per Hour: ");
            decimal rate = decimal.Parse(Console.ReadLine());

            var emp = new PartTimeEmployee(id, name, hours, rate);
            employeeService.AddEmployee(emp);
        }
    }
}
