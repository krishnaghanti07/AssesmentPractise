using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Course_Registration_System
{
    // =========================
    // Student Class
    // =========================
    public class Student
    {
        public string StudentId { get; private set; }
        public string Name { get; private set; }
        public string Major { get; private set; }
        public int MaxCredits { get; private set; }

        public List<string> CompletedCourses { get; private set; }
        public List<Course> RegisteredCourses { get; private set; }

        public Student(string id, string name, string major, int maxCredits = 18, List<string> completedCourses = null)
        {
            StudentId = id;
            Name = name;
            Major = major;
            MaxCredits = maxCredits;
            CompletedCourses = completedCourses ?? new List<string>();
            RegisteredCourses = new List<Course>();
        }

        public int GetTotalCredits()
        {
            // TODO: Return sum of credits of all RegisteredCourses
            // throw new NotImplementedException();

            int totalCredits = 0;
            foreach (Course course in RegisteredCourses)
            {
                totalCredits += course.Credits;
            }
            return totalCredits;
        }

        public bool CanAddCourse(Course course)
        {
            // TODO:
            // 1. Course should not already be registered
            // 2. Total credits + course credits <= MaxCredits
            // 3. Course prerequisites must be satisfied
            // throw new NotImplementedException();

            if (RegisteredCourses.Any(c => c.CourseCode == course.CourseCode))
            {
                return false;
            }
            if (MaxCredits < (GetTotalCredits() + MaxCredits))
            {
                return false;
            }
            foreach (string prereq in course.Prerequisites)
            {
                if (!CompletedCourses.Contains(prereq))
                {
                    return false;
                }
            }
            return true;
        }

        public bool AddCourse(Course course)
        {
            // TODO:
            // 1. Call CanAddCourse
            // 2. Check course capacity
            // 3. Add course to RegisteredCourses
            // 4. Call course.EnrollStudent()
            // throw new NotImplementedException();

            if (!CanAddCourse (course))
            {
                return false;
            }
            if (course.IsFull())
            {
                return false;
            }
            RegisteredCourses.Add(course);
            course.EnrollStudent();
            return true;
        }

        public bool DropCourse(string courseCode)
        {
            // TODO:
            // 1. Find course by code
            // 2. Remove from RegisteredCourses
            // 3. Call course.DropStudent()
            // throw new NotImplementedException();

            if (RegisteredCourses.Any(c => c.CourseCode == courseCode))
            {
                RegisteredCourses.RemoveAll(c => c.CourseCode == courseCode);
                return true;
            }
            return false;
        }

        public void DisplaySchedule()
        {
            // TODO:
            // Display course code, name, and credits
            // If no courses registered, display appropriate message
            // throw new NotImplementedException();

            foreach (Course course in RegisteredCourses)
            {
                Console.WriteLine($"Course's - Code : {course.CourseCode}, Name : {course.CourseName}, Credits : {course.Credits}");
            }
            if (RegisteredCourses.Count == 0)
            {
                Console.WriteLine("No Course Registered..!");
            }
        }
    }
}
