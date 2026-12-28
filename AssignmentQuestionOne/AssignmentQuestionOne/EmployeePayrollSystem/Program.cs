
using System;

namespace EmployeePayrollSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            EmployeeManager manager = new EmployeeManager();

            EmployeeReport report = new EmployeeReport();

            // Subscribe to salary event
            manager.SalaryCalculated += (name) =>
            {
                Console.WriteLine("Salary calculated successfully for " + name);
            };

            int choice = 0;

            do
            {
                Console.WriteLine("\n===== EMPLOYEE PAYROLL MANAGEMENT =====");

                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. Update Employee");
                Console.WriteLine("3. Delete Employee");
                Console.WriteLine("4. Search Employee");
                Console.WriteLine("5. Display All Employees");
                Console.WriteLine("6. Calculate Employee Salary");

                Console.WriteLine("\n===== EMPLOYEE REPORTS =====");

                Console.WriteLine("7. Employees Earning Above 40000");
                Console.WriteLine("8. Highest Paid Employee");
                Console.WriteLine("9. Lowest Paid Employee");
                Console.WriteLine("10. Group By Department");
                Console.WriteLine("11. Average Salary Department Wise");
                Console.WriteLine("12. Employees With Attendance Below 20 Days");
                Console.WriteLine("13. Sort Employees By Salary");
                Console.WriteLine("14. Employee Count Department Wise");
                Console.WriteLine("15. Total Monthly Salary Expense");

                Console.WriteLine("16. Exit");

                Console.Write("\nEnter your choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        manager.AddEmployee();
                        break;

                    case 2:
                        manager.UpdateEmployee();
                        break;

                    case 3:
                        manager.DeleteEmployee();
                        break;

                    case 4:
                        manager.SearchEmployee();
                        break;

                    case 5:
                        manager.DisplayEmployees();
                        break;

                    case 6:
                        manager.CalculateEmployeeSalary();
                        break;

                    case 7:
                        report.GetHighSalaryEmployees(manager.Employees);
                        break;

                    case 8:
                        report.GetHighestPaidEmployee(manager.Employees);
                        break;

                    case 9:
                        report.GetLowestPaidEmployee(manager.Employees);
                        break;

                    case 10:
                        report.GroupByDepartment(manager.Employees);
                        break;

                    case 11:
                        report.DepartmentAverageSalary(manager.Employees);
                        break;

                    case 12:
                        report.LowAttendanceEmployees(manager.Employees);
                        break;

                    case 13:
                        report.SortBySalary(manager.Employees);
                        break;

                    case 14:
                        manager.UpdateDepartmentCount();

                        foreach (var item in manager.DepartmentCount)
                        {
                            Console.WriteLine(item.Key + " : " + item.Value);
                        }
                        break;

                    case 15:
                        report.TotalSalaryExpense(manager.Employees);
                        break;

                    case 16:
                        Console.WriteLine("Thank you for using Employee Payroll System!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (choice != 16);
        }
    }
}
