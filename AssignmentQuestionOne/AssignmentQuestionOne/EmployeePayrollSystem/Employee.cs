
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeePayrollSystem
{
    // Abstract base class
    public abstract class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public double BasicSalary { get; set; }

        // Attendance array for 30 days
        public int[] Attendance { get; set; } = new int[30];

        // Calculate present days
        public int PresentDays()
        {
            int count = 0;

            for (int i = 0; i < Attendance.Length; i++)
            {
                if (Attendance[i] == 1)
                {
                    count++;
                }
            }

            return count;
        }

        // Abstract salary method
        public abstract double CalculateSalary();
    }

    // Permanent Employee
    public class PermanentEmployee : Employee
    {
        public override double CalculateSalary()
        {
            double salary = (BasicSalary / 30) * PresentDays();

            double allowance = BasicSalary * 0.10;

            return salary + allowance;
        }
    }

    // Contract Employee
    public class ContractEmployee : Employee
    {
        public override double CalculateSalary()
        {
            double salary = (BasicSalary / 30) * PresentDays();

            return salary;
        }
    }

    // Employee Manager
    public class EmployeeManager
    {
        private List<Employee> employees = new List<Employee>();

        private HashSet<int> employeeIds = new HashSet<int>();

        private Dictionary<string, int> departmentCount =
            new Dictionary<string, int>();

        // Event
        public event Action<string> SalaryCalculated;

        // Add Employee
        public void AddEmployee()
        {
            Console.Write("Enter Employee ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            if (employeeIds.Contains(id))
            {
                Console.WriteLine("Employee ID already exists!");
                return;
            }

            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Department: ");
            string department = Console.ReadLine() ?? "";

            Console.Write("Enter Basic Salary: ");
            double salary = Convert.ToDouble(Console.ReadLine());

            if (salary <= 0)
            {
                Console.WriteLine("Salary must be greater than zero!");
                return;
            }

            Console.WriteLine("1. Permanent Employee");
            Console.WriteLine("2. Contract Employee");

            Console.Write("Enter Employee Type: ");
            int type = Convert.ToInt32(Console.ReadLine());

            Employee emp;

            if (type == 1)
            {
                emp = new PermanentEmployee();
            }
            else if (type == 2)
            {
                emp = new ContractEmployee();
            }
            else
            {
                Console.WriteLine("Invalid employee type!");
                return;
            }

            emp.EmployeeId = id;
            emp.Name = name;
            emp.Department = department;
            emp.BasicSalary = salary;

            // Accept attendance for 30 days
            for (int i = 0; i < 30; i++)
            {
                Console.Write("Day " + (i + 1) + " (1=Present, 0=Absent): ");

                int value = Convert.ToInt32(Console.ReadLine());

                if (value == 0 || value == 1)
                {
                    emp.Attendance[i] = value;
                }
                else
                {
                    Console.WriteLine("Enter only 0 or 1!");
                    i--;
                }
            }

            employees.Add(emp);
            employeeIds.Add(id);

            Console.WriteLine("Employee added successfully!");
        }

        // Update Employee
        public void UpdateEmployee()
        {
            Console.Write("Enter Employee ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Employee emp = employees.FirstOrDefault(e => e.EmployeeId == id);

            if (emp == null)
            {
                Console.WriteLine("Employee not found!");
                return;
            }

            Console.Write("Enter New Name: ");
            emp.Name = Console.ReadLine() ?? "";

            Console.Write("Enter New Department: ");
            emp.Department = Console.ReadLine() ?? "";

            Console.Write("Enter New Basic Salary: ");
            double salary = Convert.ToDouble(Console.ReadLine());

            if (salary <= 0)
            {
                Console.WriteLine("Invalid salary!");
                return;
            }

            emp.BasicSalary = salary;

            for (int i = 0; i < 30; i++)
            {
                Console.Write("Day " + (i + 1) + " (1=Present, 0=Absent): ");

                int value = Convert.ToInt32(Console.ReadLine());

                if (value == 0 || value == 1)
                {
                    emp.Attendance[i] = value;
                }
                else
                {
                    Console.WriteLine("Enter only 0 or 1!");
                    i--;
                }
            }

            Console.WriteLine("Employee updated successfully!");
        }

        // Delete Employee
        public void DeleteEmployee()
        {
            Console.Write("Enter Employee ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Employee emp = employees.FirstOrDefault(e => e.EmployeeId == id);

            if (emp == null)
            {
                Console.WriteLine("Employee not found!");
                return;
            }

            employees.Remove(emp);
            employeeIds.Remove(id);

            Console.WriteLine("Employee deleted successfully!");
        }

        // Search Employee
        public void SearchEmployee()
        {
            Console.Write("Enter Employee ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Employee emp = employees.FirstOrDefault(e => e.EmployeeId == id);

            if (emp == null)
            {
                Console.WriteLine("Employee not found!");
                return;
            }

            DisplayEmployee(emp);
        }

        // Display All Employees
        public void DisplayEmployees()
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("No employee records found!");
                return;
            }

            foreach (Employee emp in employees)
            {
                DisplayEmployee(emp);
            }
        }

        // Display Employee Details
        private void DisplayEmployee(Employee emp)
        {
            Console.WriteLine("\n------ Employee Details ------");

            Console.WriteLine("Employee ID: " + emp.EmployeeId);
            Console.WriteLine("Name: " + emp.Name);
            Console.WriteLine("Department: " + emp.Department);
            Console.WriteLine("Basic Salary: " + emp.BasicSalary);
            Console.WriteLine("Present Days: " + emp.PresentDays());

            Console.WriteLine("Employee Type: " +
                (emp is PermanentEmployee ? "Permanent" : "Contract"));

            Console.WriteLine("Monthly Salary: " + emp.CalculateSalary());
        }

        // Calculate Salary and trigger event
        public void CalculateEmployeeSalary()
        {
            Console.Write("Enter Employee ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Employee emp = employees.FirstOrDefault(e => e.EmployeeId == id);

            if (emp == null)
            {
                Console.WriteLine("Employee not found!");
                return;
            }

            double salary = emp.CalculateSalary();

            Console.WriteLine("Monthly Salary: " + salary);

            SalaryCalculated?.Invoke(emp.Name);
        }

        // Access employee list
        public List<Employee> Employees => employees;

        // Department count
        public Dictionary<string, int> DepartmentCount => departmentCount;

        // Update department count
        public void UpdateDepartmentCount()
        {
            departmentCount.Clear();

            foreach (Employee emp in employees)
            {
                if (departmentCount.ContainsKey(emp.Department))
                {
                    departmentCount[emp.Department]++;
                }
                else
                {
                    departmentCount.Add(emp.Department, 1);
                }
            }
        }
    }
}
