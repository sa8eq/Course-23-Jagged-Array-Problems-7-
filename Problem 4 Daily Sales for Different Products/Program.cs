using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


internal class Program
{
    static void Main(string[] args)
    {
        int[][] productSales = new int[3][];
        productSales[0] = new int[] { 100, 200, 150 };
        productSales[1] = new int[] { 300, 400 };      
        productSales[2] = new int[] { 500, 600, 550, 700 };


        Console.WriteLine("Sales Data:");
        for (int i = 0; i < productSales.Length; i++)
        {
            Console.Write($"Product {i + 1}: ");
            foreach (int sale in productSales[i])
            {
                Console.Write(sale + " ");
            }
            Console.WriteLine();
        }
    }
}

