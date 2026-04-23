using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Features_of_c_
{


    class Student
    {
        public string Name { get; set; }
        public int Marks { get; set; }
        public int Attendance { get; set; }
        public int Participation { get; set; }
    }
    internal class Program
    {
        delegate void StudentEvaluation(Student s);
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>()
        {
            new Student { Name = "Ashwin", Marks = 70, Attendance = 85, Participation = 20 },
            new Student { Name = "Rahul", Marks = 45, Attendance = 75, Participation = 15 },
            new Student { Name = "Sneha", Marks = 90, Attendance = 95, Participation = 25 },
            new Student { Name = "Riya", Marks = 55, Attendance = 60, Participation = 10 }
        };

            // Anonymous method assigned to delegate
            StudentEvaluation evaluateStudent = delegate (Student s)
            {
                int total = s.Marks + s.Attendance + s.Participation;

                Console.WriteLine("----------- Student Report -----------");
                Console.WriteLine("Name: " + s.Name);
                Console.WriteLine("Marks: " + s.Marks);
                Console.WriteLine("Attendance: " + s.Attendance);
                Console.WriteLine("Participation: " + s.Participation);
                Console.WriteLine("Total Score: " + total);

                if (total >= 150)
                {
                    Console.WriteLine("Performance: Excellent");
                }
                else if (total >= 100)
                {
                    Console.WriteLine("Performance: Good");
                }
                else
                {
                    Console.WriteLine("Performance: Needs Improvement");
                }

                Console.WriteLine();
            };

            // Calling the anonymous method for each student
            foreach (Student s in students)
            {
                evaluateStudent(s);
            }

            // Lambda expression to check eligibility
            Func<Student, bool> isEligible = s => s.Marks > 50;

            Console.WriteLine("Eligible Students (Marks > 50):");
            foreach (Student s in students)
            {
                if (isEligible(s))
                {
                    Console.WriteLine(s.Name + " is eligible.");
                }
            }

            Console.WriteLine();

            // Lambda expression to filter students based on performance
            List<Student> filteredStudents = students.Where(s => s.Marks > 50).ToList();

            Console.WriteLine("Filtered Students (Good Performance):");
            foreach (Student s in filteredStudents)
            {
                Console.WriteLine(s.Name + " - Marks: " + s.Marks);
            }

            Console.ReadLine();

        }
    }
}



