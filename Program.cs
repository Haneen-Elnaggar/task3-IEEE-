using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task3_IEEE_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] names = new string[3];
            int[] grades = new int[3];

            for (int i = 1; i <= names.Length; i++)
            {
                Console.Write($"Enter name of student {i}: ");
                names[i - 1] = Console.ReadLine();
                Console.Write($"Enter grade of {names[i-1]}: ");
                grades[i - 1] = Convert.ToInt32(Console.ReadLine());
            }

            double sum = 0;
            foreach (int item in grades)
            {
                sum += item;
            }

            double avg = sum / 3 ;
            Console.WriteLine($"Average grade = {avg}");

            Console.Write("Students above average: ");
            for(int i=0; i<names.Length; i++)
            {
                if(avg < grades[i])
                {
                    Console.WriteLine(names[i]);
                }
            }

        }
    }
}
