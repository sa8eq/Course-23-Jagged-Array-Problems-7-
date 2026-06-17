using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        int[][] students = new int[3][];
        students[0] = new int[3] { 90, 85, 88 };
        students[1] = new int[2] { 76, 80 };
        students[2] = new int[4] { 92, 93, 89, 85 };

        for (int i = 0; i < students.Length; i++)
        {   
                Console.WriteLine($"Student {i + 1}: {string.Join(", ", students[i])}");   
        }
    }
}

