namespace StudentManagementSystem
{
    public class Student
    {
        // Properties
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Department { get; set; } = string.Empty;
        public int[] Marks { get; set; } = new int[5];

        // Collection
        private List<Student> studentslist = new List<Student>();

        // Public access to student records
        public List<Student> Students => studentslist;

        // Calculate Total Marks
        public int CalculateTotal()
        {
            int total = 0;

            for (int i = 0; i < Marks.Length; i++)
            {
                total = total + Marks[i];
            }

            return total;
        }

        // Calculate Average Marks
        public double CalculateAverage()
        {
            int total = CalculateTotal();
            double avg = total / 5.0;

            return avg;
        }

        // Calculate Pass or Fail
        public string GetResult()
        {
            for (int i = 0; i < Marks.Length; i++)
            {
                if (Marks[i] < 35)
                {
                    return "Fail";
                }
            }

            return "Pass";
        }

        // Add Student
        public void AddStudent()
        {
            Student s = new Student();

            Console.Write("Enter Student ID: ");
            s.StudentId = Convert.ToInt32(Console.ReadLine());

            if (studentslist.Any(x => x.StudentId == s.StudentId))
            {
                Console.WriteLine("Student ID already exists!");
                return;
            }

            Console.Write("Enter Student Name: ");
            s.StudentName = Console.ReadLine() ?? "";

            Console.Write("Enter Age: ");
            s.Age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Department: ");
            s.Department = Console.ReadLine() ?? "";

            s.Marks = new int[5];

            for (int i = 0; i < s.Marks.Length; i++)
            {
                Console.Write($"Enter Subject {i + 1} Marks: ");
                int mark = Convert.ToInt32(Console.ReadLine());

                if (mark >= 0 && mark <= 100)
                {
                    s.Marks[i] = mark;
                }
                else
                {
                    Console.WriteLine("Invalid marks! Enter marks between 0 and 100.");
                    i--;
                }
            }

            studentslist.Add(s);

            Console.WriteLine("Student Added Successfully!");
        }

        // Update Student
        public void UpdateStudent()
        {
            Console.Write("Enter Student ID to Update: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Student s = studentslist.FirstOrDefault(x => x.StudentId == id);

            if (s == null)
            {
                Console.WriteLine("Student Not Found!");
                return;
            }

            Console.Write("Enter New Student Name: ");
            s.StudentName = Console.ReadLine() ?? "";

            Console.Write("Enter New Age: ");
            s.Age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter New Department: ");
            s.Department = Console.ReadLine() ?? "";

            for (int i = 0; i < s.Marks.Length; i++)
            {
                Console.Write($"Enter New Subject {i + 1} Marks: ");
                int mark = Convert.ToInt32(Console.ReadLine());

                if (mark >= 0 && mark <= 100)
                {
                    s.Marks[i] = mark;
                }
                else
                {
                    Console.WriteLine("Invalid Marks! Enter between 0 and 100.");
                    i--;
                }
            }

            Console.WriteLine("Student Updated Successfully!");
        }

        // Delete Student
        public void DeleteStudent()
        {
            Console.Write("Enter Student ID to Delete: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Student s = studentslist.FirstOrDefault(x => x.StudentId == id);

            if (s == null)
            {
                Console.WriteLine("Student Not Found!");
                return;
            }

            studentslist.Remove(s);

            Console.WriteLine("Student Deleted Successfully!");
        }

        // Search Student
        public void SearchStudent()
        {
            Console.Write("Enter Student ID to Search: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Student s = studentslist.FirstOrDefault(x => x.StudentId == id);

            if (s == null)
            {
                Console.WriteLine("Student Not Found!");
                return;
            }

            DisplayStudentDetails(s);
        }

        // Display All Students
        public void DisplayAllStudents()
        {
            if (studentslist.Count == 0)
            {
                Console.WriteLine("No student records found!");
                return;
            }

            foreach (Student s in studentslist)
            {
                DisplayStudentDetails(s);
            }
        }

        // Common Student Display Method
        private void DisplayStudentDetails(Student s)
        {
            Console.WriteLine("\n------ Student Details ------");

            Console.WriteLine($"Student ID: {s.StudentId}");
            Console.WriteLine($"Student Name: {s.StudentName}");
            Console.WriteLine($"Age: {s.Age}");
            Console.WriteLine($"Department: {s.Department}");

            Console.WriteLine("Subject Marks:");

            for (int i = 0; i < s.Marks.Length; i++)
            {
                Console.WriteLine($"Subject {i + 1}: {s.Marks[i]}");
            }

            Console.WriteLine($"Total Marks: {s.CalculateTotal()}");
            Console.WriteLine($"Average Marks: {s.CalculateAverage()}");
            Console.WriteLine($"Result: {s.GetResult()}");
        }
    }
}