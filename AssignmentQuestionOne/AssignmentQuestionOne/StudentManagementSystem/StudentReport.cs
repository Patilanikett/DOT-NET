namespace StudentManagementSystem
{
    public class StudentReport
    {
        // 1. Students scoring above 75%
        public void GetAbove75Students(List<Student> students)
        {
            var result = students
                .Where(s => s.CalculateAverage() > 75);

            foreach (Student s in result)
            {
                DisplayStudent(s);
            }
        }

        // 2. Student with highest marks
        public void GetTopper(List<Student> students)
        {
            Student topper = students.OrderByDescending(s => s.CalculateTotal()).FirstOrDefault();

            if (topper == null)
            {
                Console.WriteLine("No student records found!");
                return;
            }

            Console.WriteLine("\n------ Topper Details ------");
            DisplayStudent(topper);
        }

        // 3. Students who failed
        public void GetFailedStudents(List<Student> students)
        {
            var result = students
                .Where(s => s.GetResult() == "Fail");

            if (!result.Any())
            {
                Console.WriteLine("No failed students found!");
                return;
            }

            foreach (Student s in result)
            {
                DisplayStudent(s);
            }
        }

        // 4. Students grouped by department
        public void GroupByDepartment(List<Student> students)
        {
            var result = students.GroupBy(s => s.Department);

            foreach (var group in result)
            {
                Console.WriteLine("\nDepartment: " + group.Key);

                foreach (Student s in group)
                {
                    Console.WriteLine(s.StudentName);
                }
            }
        }

        // 5. Average marks of all students
        public void GetOverallAverage(List<Student> students)
        {
            if (students.Count == 0)
            {
                Console.WriteLine("No student records found!");
                return;
            }

            double average = students.Average(s => s.CalculateAverage());

            Console.WriteLine("Overall Average: " + average);
        }

        // 6. Students sorted by name
        public void SortStudentsByName(List<Student> students)
        {
            var result = students.OrderBy(s => s.StudentName);

            foreach (Student s in result)
            {
                Console.WriteLine(s.StudentName);
            }
        }

        // 7. Total number of passed students
        public void CountPassedStudents(List<Student> students)
        {
            int count = students.Count(s => s.GetResult() == "Pass");

            Console.WriteLine("Total Passed Students: " + count);
        }

        // Common display method
        private void DisplayStudent(Student s)
        {
            Console.WriteLine("\nStudent ID: " + s.StudentId);
            Console.WriteLine("Name: " + s.StudentName);
            Console.WriteLine("Department: " + s.Department);
            Console.WriteLine("Total Marks: " + s.CalculateTotal());
            Console.WriteLine("Average: " + s.CalculateAverage());
            Console.WriteLine("Result: " + s.GetResult());
        }
    }
}