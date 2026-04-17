using System;

namespace CourseEncapsulation
{
    // Course Class
    public class Course
    {
        private int _grade;

        public int Grade
        {
            get { return _grade; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    _grade = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException("Grade must be between 0 and 100");
                }
            }
        }

        public bool IsPass
        {
            get { return _grade >= 50; }
        }
    }

    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            // Test the Course class
            Course myCourse = new Course();

            // Test valid grade
            myCourse.Grade = 85;
            Console.WriteLine($"Grade: {myCourse.Grade}");
            Console.WriteLine($"Is Pass: {myCourse.IsPass}");

            // Test another grade
            myCourse.Grade = 45;
            Console.WriteLine($"\nGrade: {myCourse.Grade}");
            Console.WriteLine($"Is Pass: {myCourse.IsPass}");

            // Test invalid grade (will throw exception)
            try
            {
                myCourse.Grade = 150;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}