namespace StudentManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student = new Student();
            StudentReport report = new StudentReport();

            int choice = 0;

            do
            {
                Console.WriteLine("\n===== STUDENT MANAGEMENT SYSTEM =====");

                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. Update Student");
                Console.WriteLine("3. Delete Student");
                Console.WriteLine("4. Search Student");
                Console.WriteLine("5. Display All Students");

                Console.WriteLine("\n===== STUDENT REPORTS =====");

                Console.WriteLine("6. Students Scoring Above 75%");
                Console.WriteLine("7. Student With Highest Marks");
                Console.WriteLine("8. Students Who Failed");
                Console.WriteLine("9. Group Students By Department");
                Console.WriteLine("10. Average Marks Of All Students");
                Console.WriteLine("11. Sort Students By Name");
                Console.WriteLine("12. Total Passed Students");

                Console.WriteLine("\n13. Exit");

                Console.Write("\nEnter your choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        student.AddStudent();
                        break;

                    case 2:
                        student.UpdateStudent();
                        break;

                    case 3:
                        student.DeleteStudent();
                        break;

                    case 4:
                        student.SearchStudent();
                        break;

                    case 5:
                        student.DisplayAllStudents();
                        break;

                    case 6:
                        report.GetAbove75Students(student.Students);
                        break;

                    case 7:
                        report.GetTopper(student.Students);
                        break;

                    case 8:
                        report.GetFailedStudents(student.Students);
                        break;

                    case 9:
                        report.GroupByDepartment(student.Students);
                        break;

                    case 10:
                        report.GetOverallAverage(student.Students);
                        break;

                    case 11:
                        report.SortStudentsByName(student.Students);
                        break;

                    case 12:
                        report.CountPassedStudents(student.Students);
                        break;

                    case 13:
                        Console.WriteLine("Thank you for using Student Management System!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }

            } while (choice != 13);
        }
    }
}