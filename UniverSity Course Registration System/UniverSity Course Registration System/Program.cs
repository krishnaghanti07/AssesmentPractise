using System;
using System.Collections.Generic;

namespace University_Course_Registration_System
{
    class Program
    {
        static void Main()
        {
            UniversitySystem system = new UniversitySystem();
            bool exit = false;

            Console.WriteLine("Welcome to University Course Registration System");

            while (!exit)
            {
                Console.WriteLine("\n1. Add Course");
                Console.WriteLine("2. Add Student");
                Console.WriteLine("3. Register Student for Course");
                Console.WriteLine("4. Drop Student from Course");
                Console.WriteLine("5. Display All Courses");
                Console.WriteLine("6. Display Student Schedule");
                Console.WriteLine("7. Display System Summary");
                Console.WriteLine("8. Exit");

                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Course Code: ");
                            string code = Console.ReadLine();

                            Console.Write("Course Name: ");
                            string name = Console.ReadLine();

                            Console.Write("Credits: ");
                            int credits = int.Parse(Console.ReadLine());

                            Console.Write("Max Capacity: ");
                            int cap = int.Parse(Console.ReadLine());

                            Console.Write("Prerequisites (comma-separated or blank): ");
                            string pre = Console.ReadLine();
                            List<string> prereqs = string.IsNullOrWhiteSpace(pre)
                                ? new List<string>()
                                : new List<string>(pre.Split(','));

                            system.AddCourse(code, name, credits, cap, prereqs);
                            Console.WriteLine("Course added successfully.");
                            break;

                        case "2":
                            Console.Write("Student ID: ");
                            string sid = Console.ReadLine();

                            Console.Write("Name: ");
                            string sname = Console.ReadLine();

                            Console.Write("Major: ");
                            string major = Console.ReadLine();

                            system.AddStudent(sid, sname, major);
                            Console.WriteLine("Student added successfully.");
                            break;

                        case "3":
                            Console.Write("Student ID: ");
                            sid = Console.ReadLine();

                            Console.Write("Course Code: ");
                            code = Console.ReadLine();

                            Console.WriteLine(system.RegisterStudentForCourse(sid, code)
                                ? "Registration successful."
                                : "Registration failed.");
                            break;

                        case "4":
                            Console.Write("Student ID: ");
                            sid = Console.ReadLine();

                            Console.Write("Course Code: ");
                            code = Console.ReadLine();

                            Console.WriteLine(system.DropStudentFromCourse(sid, code)
                                ? "Course dropped."
                                : "Drop failed.");
                            break;

                        case "5":
                            system.DisplayAllCourses();
                            break;

                        case "6":
                            Console.Write("Student ID: ");
                            sid = Console.ReadLine();
                            system.DisplayStudentSchedule(sid);
                            break;

                        case "7":
                            system.DisplaySystemSummary();
                            break;

                        case "8":
                            exit = true;
                            break;

                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}
