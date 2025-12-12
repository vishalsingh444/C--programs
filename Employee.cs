
namespace EmployeeManagement
{
    public abstract class Employee
    {
        public int Id { get; private set; }
        public string Name { get; set; }

        public Employee(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public abstract decimal CalculateSalary(); 
    }

    // ------------------------------
    // Inheritance + Polymorphism
    // ------------------------------
    public class FullTimeEmployee : Employee
    {
        public decimal MonthlySalary { get; set; }

        public FullTimeEmployee(int id, string name, decimal salary)
            : base(id, name) { MonthlySalary = salary; }

        public override decimal CalculateSalary()
        {
            return MonthlySalary;
        }
    }

    public class PartTimeEmployee : Employee
    {
        public int HoursWorked { get; set; }
        public decimal RatePerHour { get; set; }

        public PartTimeEmployee(int id, string name, int hours, decimal rate)
            : base(id, name)
        {
            HoursWorked = hours;
            RatePerHour = rate;
        }

        public override decimal CalculateSalary()
        {
            return HoursWorked * RatePerHour;
        }
    }
}