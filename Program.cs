using System;
using System.Linq;

namespace SydneyHotel
{
    class Program
    {
        class ReservationDetail
        {
            public string customerName { get; set; }
            public int nights { get; set; }
            public string roomService { get; set; }
            public double totalPrice { get; set; }
        }

        static double Price(int night, string isRoomService)
        {
            double price = 0;

            if (night > 0 && night <= 3)
            {
                price = 100 * night;
            }
            else if (night > 3 && night <= 10)
            {
                price = 80.5 * night;
            }
            else if (night > 10 && night <= 20)
            {
                price = 75.3 * night;
            }

            if (isRoomService.ToLower() == "yes")
            {
                return price + (price * 0.1);
            }
            else
            {
                return price;
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine(".................Welcome to Sydney Hotel...............");

            // TASK 4 - CHANGE 1: Display current date and time
            Console.WriteLine($"Date and Time: {DateTime.Now}");

            Console.Write("\nEnter no. of Customer: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("\n------------------------------------------------------------\n");

            ReservationDetail[] rd = new ReservationDetail[n];

            for (int i = 0; i < n; i++)
            {
                rd[i] = new ReservationDetail();

                Console.Write("Enter customer name: ");
                rd[i].customerName = Console.ReadLine();

                Console.Write("Enter the number of nights: ");
                rd[i].nights = Convert.ToInt32(Console.ReadLine());

                if (rd[i].nights < 1 || rd[i].nights > 20)
                {
                    Console.WriteLine("Number of nights must be between 1 and 20.");

                    Console.Write("Enter the number of nights again: ");
                    rd[i].nights = Convert.ToInt32(Console.ReadLine());
                }

                Console.Write("Enter yes/no to indicate whether you want room service: ");
                rd[i].roomService = Console.ReadLine();

                rd[i].totalPrice = Price(rd[i].nights, rd[i].roomService);

                Console.WriteLine(
                    $"The total price from {rd[i].customerName} is ${rd[i].totalPrice}");

                Console.WriteLine(
                    "\n------------------------------------------------------------");
            }

            var minResult = rd
                .Select((x, index) => new
                {
                    Price = x.totalPrice,
                    Index = index
                })
                .OrderBy(x => x.Price)
                .First();

            var maxResult = rd
                .Select((x, index) => new
                {
                    Price = x.totalPrice,
                    Index = index
                })
                .OrderByDescending(x => x.Price)
                .First();

            ReservationDetail minrd = rd[minResult.Index];
            ReservationDetail maxrd = rd[maxResult.Index];

            Console.WriteLine("\n\t\tSummary of Reservation");
            Console.WriteLine("------------------------------------------------------------");

            // TASK 4 - CHANGE 2: Display total number of customers
            Console.WriteLine($"Total Customers: {n}");

            Console.WriteLine("\nName\t\tNights\t\tRoom Service\tCharge");

            Console.WriteLine(
                $"{minrd.customerName}\t\t{minrd.nights}\t\t{minrd.roomService}\t\t${minrd.totalPrice}");

            Console.WriteLine(
                $"{maxrd.customerName}\t\t{maxrd.nights}\t\t{maxrd.roomService}\t\t${maxrd.totalPrice}");

            Console.WriteLine("\n------------------------------------------------------------");

            Console.WriteLine(
                $"The customer spending most is {maxrd.customerName} ${maxrd.totalPrice}");

            Console.WriteLine(
                $"The customer spending least is {minrd.customerName} ${minrd.totalPrice}");

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadLine();
        }
    }
}
