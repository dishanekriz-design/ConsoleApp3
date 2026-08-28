using System;

class Program
{
    static void Main()
    {
        string[] Students = { "Student A.", "Student B.", "Student C.", "Student D. " };

        int[,] scores = new int[4, 3];
        int[] totals = new int[4];

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"--- Enter scores for {students[i]} ---");

            for (int j = 0; j < 3; j++)
            {
                Console.Write($"Exam {j + 1}: ");
                scores[i, j] = Convert.ToInt32(Console.ReadLine());

                totals[i] += scores[i, j];
            }
            Console.WriteLine();
        }

        Console.WriteLine("\n-------------------------------------------");
        Console.WriteLine("{0,-12} {1,-8} {2,-8} {3,-8} {4,-8}", "", "Exam 1", "Exam 2", "Exam 3", "Total");
        Console.WriteLine("-------------------------------------------");

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine("{0,-12} {1,-8} {2,-8} {3,-8} {4,-8}",
                Students[i],
                scores[i, 0],
                scores[i, 1],
                scores[i, 2],
                totals[i]);
        }

        Console.WriteLine("-------------------------------------------");
    }
}