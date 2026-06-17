using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
internal class Program
{
    static void Main(string[] args)
    {
        //int[][] flights = new int[][]
        //{
        //    new int[] {1,2,3,4},
        //    new int[] {5,6,7},
        //    new int[] {8,9}
        //};

        //Console.WriteLine("Seats Avalible: ");
        //for (int i = 0; i < flights.Length; i++)
        //{
        //    Console.WriteLine($"Avalible Seats In Flight {i + 1}: {string.Join(", ", flights[i])}");
        //}


        bool[][] flightSeats = new bool[2][];
        flightSeats[0] = new bool[] { true, false, true }; // Flight 1
        flightSeats[1] = new bool[] { false, false, true, true }; // Flight 2


        Console.WriteLine("Seat Availability:");
        for (int i = 0; i < flightSeats.Length; i++)
        {
            Console.Write($"Flight {i + 1}: ");
            foreach (bool seat in flightSeats[i])
            {
                Console.Write(seat ? "Available " : "Occupied ");
            }
            Console.WriteLine();
        }
    }
}

