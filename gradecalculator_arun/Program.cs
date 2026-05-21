using System;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Student Grade Calculator ===");

            // Sample scores
            int[] scores = { 85, 95, 45 };

            foreach (int score in scores)
            {
                string grade;

                if (score >= 90)
                    grade = "A";
                else if (score >= 80)
                    grade = "B";
                else if (score >= 70)
                    grade = "C";
                else if (score >= 60)
                    grade = "D";
                else
                    grade = "F";

                Console.WriteLine($"Score: {score} -> Grade: {grade}");
            }

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}