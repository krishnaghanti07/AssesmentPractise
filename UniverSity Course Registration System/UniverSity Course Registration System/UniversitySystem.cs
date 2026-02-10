using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace University_Course_Registration_System
{
    // =========================
    // University System Class
    // =========================
    public class UniversitySystem
    {
        public Dictionary<string, Course> AvailableCourses { get; private set; }
        public Dictionary<string, Student> Students { get; private set; }

        public UniversitySystem()
        {
            AvailableCourses = new Dictionary<string, Course>();
            Students = new Dictionary<string, Student>();
        }

        public void AddCourse(string code, string name, int credits, int maxCapacity = 50, List<string> prerequisites = null)
        {
            // TODO:
            // 1. Throw ArgumentException if course code exists
            // 2. Create Course object
            // 3. Add to AvailableCourses
            // throw new NotImplementedException();

            if (AvailableCourses.ContainsKey (code))
            {
                throw new ArgumentException($"Course with code {code} already exists.");
            }
            Course newCourse = new Course(code, name, credits, maxCapacity, prerequisites);
            AvailableCourses.Add(code, newCourse);
        }

        public void AddStudent(string id, string name, string major, int maxCredits = 18, List<string> completedCourses = null)
        {
            // TODO:
            // 1. Throw ArgumentException if student ID exists
            // 2. Create Student object
            // 3. Add to Students dictionary
            // throw new NotImplementedException();

            if (Students.ContainsKey (id))
            {
                throw new ArgumentException($"Student with Id {id} is already exist.");
            }
            Student newStudent = new Student(id, name, major, maxCredits, completedCourses);
            Students.Add(id, newStudent);
        }

        public bool RegisterStudentForCourse(string studentId, string courseCode)
        {
            // TODO:
            // 1. Validate student and course existence
            // 2. Call student.AddCourse(course)
            // 3. Display meaningful messages
            // throw new NotImplementedException();

            if (AvailableCourses.ContainsKey(courseCode) && Students.ContainsKey(studentId))
            {
                Students[studentId].AddCourse(AvailableCourses[courseCode]);
                Console.WriteLine($"Course of CourseCode {courseCode} Added to Student with Id {studentId} Successfully");
                return true;
            }
            return false;
        }

        public bool DropStudentFromCourse(string studentId, string courseCode)
        {
            // TODO:
            // 1. Validate student existence
            // 2. Call student.DropCourse(courseCode)
            // throw new NotImplementedException();

            if (Students.ContainsKey(studentId) && AvailableCourses.ContainsKey(courseCode))
            {
                Students[studentId].DropCourse(courseCode);
                Console.WriteLine($"Students with Id {studentId} is Removed from Course of CourseCode {courseCode}");
                return true;
            }
            return false;
        }

        public void DisplayAllCourses()
        {
            // TODO:
            // Display course code, name, credits, enrollment info
            // throw new NotImplementedException();

            foreach (var course in AvailableCourses)
            {
                Console.WriteLine($"Course's - Code : {course.Value.CourseCode}, Name : {course.Value.CourseName}, Credits: {course.Value.Credits}, Enrollment : {course.Value.GetEnrollmentInfo()}");
            }
        }

        public void DisplayStudentSchedule(string studentId)
        {
            // TODO:
            // Validate student existence
            // Call student.DisplaySchedule()
            // throw new NotImplementedException();

            if (Students.ContainsKey(studentId))
            {
                Students[studentId].DisplaySchedule();
            }
            else throw new KeyNotFoundException($"The Student with Id {studentId} Not Found..!");
        }

        public void DisplaySystemSummary()
        {
            // TODO:
            // Display total students, total courses, average enrollment
            // throw new NotImplementedException();

            Console.WriteLine($"Total Students : {Students.Count}");
            Console.WriteLine($"Total Courses : {AvailableCourses.Count}");

            Console.WriteLine($"Average Enrollment : {Students.Count / AvailableCourses.Count}");
        }
    }
}
