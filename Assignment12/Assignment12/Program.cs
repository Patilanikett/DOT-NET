
using System;

class Program
{
    static void Main()
    {
        int empNo, deptNo;
        char code;
        string dept = "", designation = "";

        Console.Write("Enter Employee Number: ");
        empNo = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Department Number: ");
        deptNo = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Designation Code: ");
        code = Convert.ToChar(Console.ReadLine());

        switch (deptNo)
        {
            case 10: dept = "Purchase"; break;
            case 20: dept = "Sales"; break;
            case 30: dept = "Production"; break;
            case 40: dept = "Marketing"; break;
            case 50: dept = "Accounts"; break;
            default: dept = "Invalid Department"; break;
        }

        switch (code)
        {
            case 'M': designation = "Manager"; break;
            case 'S': designation = "Supervisor"; break;
            case 'A': designation = "Analyst"; break;
            case 's': designation = "Sales Person"; break;
            case 'a': designation = "Accountant"; break;
            default: designation = "Invalid Designation"; break;
        }

        Console.WriteLine("Employee Number: " + empNo);
        Console.WriteLine("Department Name: " + dept);
        Console.WriteLine("Designation: " + designation);
    }
}
