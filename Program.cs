using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Grade_Analyzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> grades = new List<int>();
            int[] gradeCounts = new int[5];

            for (int i = 0; i < 7; i++)
            {
                Console.Write($"Enter grade {i + 1} (0-100): ");
                
                string input = Console.ReadLine();
                if (int.TryParse(input, out int grade) && grade >= 0 && grade <= 100)
                {
                    grades.Add(grade);
                    
                    switch (grade / 10)
                    {
                        case 10: // This case handles the grade 100
                        case 9:
                            gradeCounts[0]++; // A
                            break;
                        case 8:
                            gradeCounts[1]++; // B
                            break;
                        case 7:
                            gradeCounts[2]++; // C
                            break;
                        case 6:
                            gradeCounts[3]++; // D
                            break;
                        default:
                            gradeCounts[4]++; // F
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid grade. Please enter a number between 0 and 100.");
                    i--; 
                }
            }
            Console.WriteLine("\nGrade Summary:");
            Console.WriteLine($"A: {gradeCounts[0]}");
            Console.WriteLine($"B: {gradeCounts[1]}");
            Console.WriteLine($"C: {gradeCounts[2]}");
            Console.WriteLine($"D: {gradeCounts[3]}");
            Console.WriteLine($"F: {gradeCounts[4]}");
        }
       
    }
}
