
using System;
using System.Collections.Generic;
using System.Linq;

namespace EmployeePayrollSystem
{
    public class EmployeeReport
    {
        // 1. Employees earning more than 40000
        public void GetHighSalaryEmployees(List<Employee> employees)
        {
            var result = employees
                .Where(e => e.CalculateSalary() > 40000);

            foreach (Employee e in result)
            {
                Console.WriteLine(e.Name + " - " + e.CalculateSalary());
            }
        }

        // 2. Highest paid employee
        public void GetHighestPaidEmployee(List<Employee> employees)
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found!");
                return;
            }

            var result = employees
                .OrderByDescending(e => e.CalculateSalary())
                .First();

            Console.WriteLine("Highest Paid: " + result.Name);
            Console.WriteLine("Salary: " + result.CalculateSalary());
        }

        // 3. Lowest paid employee
        public void GetLowestPaidEmployee(List<Employee> employees)
        {
            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found!");
                return;
            }

            var result = employees
                .OrderBy(e => e.CalculateSalary())
                .First();

            Console.WriteLine("Lowest Paid: " + result.Name);
            Console.WriteLine("Salary: " + result.CalculateSalary());
        }

        // 4. Group employees by department
        public void GroupByDepartment(List<Employee> employees)
        {
            var result = employees.GroupBy(e => e.Department);

            foreach (var group in result)
            {
                Console.WriteLine("\nDepartment: " + group.Key);

                foreach (Employee e in group)
                {
                    Console.WriteLine(e.Name);
                }
            }
        }

        // 5. Average salary department-wise
        public void DepartmentAverageSalary(List<Employee> employees)
        {
            var result = employees.GroupBy(e => e.Department);

            foreach (var group in result)
            {
                double average = group.Average(e => e.CalculateSalary());

                Console.WriteLine(group.Key + " Average Salary: " + average);
            }
        }

        // 6. Employees with attendance below 20 days
        public void LowAttendanceEmployees(List<Employee> employees)
        {
            var result = employees.Where(e => e.PresentDays() < 20);

            foreach (Employee e in result)
            {
                Console.WriteLine(e.Name + " - " + e.PresentDays() + " days");
            }
        }

        // 7. Sort employees by salary
        public void SortBySalary(List<Employee> employees)
        {
            var result = employees.OrderBy(e => e.CalculateSalary());

            foreach (Employee e in result)
            {
                Console.WriteLine(e.Name + " - " + e.CalculateSalary());
            }
        }

        // 8. Employee count department-wise
        public void EmployeeCountByDepartment(List<Employee> employees)
        {
            var result = employees.GroupBy(e => e.Department);

            foreach (var group in result)
            {
                Console.WriteLine(group.Key + " : " + group.Count());
            }
        }

        // 9. Total monthly salary expense
        public void TotalSalaryExpense(List<Employee> employees)
        {
            double total = employees.Sum(e => e.CalculateSalary());

            Console.WriteLine("Total Monthly Salary Expense: " + total);
        }

        // Display all reports
        public void ShowReports(List<Employee> employees)
        {
            Console.WriteLine("\n--- Employees earning above 40000 ---");
            GetHighSalaryEmployees(employees);

            Console.WriteLine("\n--- Highest Paid Employee ---");
            GetHighestPaidEmployee(employees);

            Console.WriteLine("\n--- Lowest Paid Employee ---");
            GetLowestPaidEmployee(employees);

            Console.WriteLine("\n--- Department Wise Employees ---");
            GroupByDepartment(employees);

            Console.WriteLine("\n--- Department Average Salary ---");
            DepartmentAverageSalary(employees);

            Console.WriteLine("\n--- Employees with Low Attendance ---");
            LowAttendanceEmployees(employees);

            Console.WriteLine("\n--- Employees Sorted By Salary ---");
            SortBySalary(employees);

            Console.WriteLine("\n--- Employee Count By Department ---");
            EmployeeCountByDepartment(employees);

            Console.WriteLine("\n--- Total Salary Expense ---");
            TotalSalaryExpense(employees);
        }
    }
}
