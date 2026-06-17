using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        string[][] rows = new string[][]
        {
            new string[5],
            new string[4],
            new string[3],
            new string[6],
            new string[2]

        };
        int StudentCount = 0;
        for (int i = 0; i < rows.Length; i++)
        {
            string Row = "Row " + (i + 1).ToString();
            for (int j = 0; j < rows[i].Length; j++)
            {
                rows[i][j] = "Student " + (++StudentCount).ToString();
            }
        }

        for (int i = 0; i < rows.Length; i++)
        {
            Console.WriteLine($"Row {i + 1}: {string.Join(", ", rows[i])}");
        }
    }
}

