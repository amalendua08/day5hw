using System;
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("enter the number of attendees to register:");
            int numAttendees = Convert.ToInt32(Console.ReadLine());
            string[] names = new string[numAttendees];
            int count = 0;

            for (int i = 0; i <numAttendees; i++)
            {
                Console.Write($"Enter full name for attendee {i + 1}: ");
                string name = Console.ReadLine();

                if (name.ToLower() == "exit")
                {
                    Console.WriteLine("Registration stopped.");
                    break;
                }

                if (string.IsNullOrWhiteSpace(name) || name.Length < 3)
                {
                    Console.WriteLine("Invalid name! Please enter at least 3 characters.");
                    i--;
                    continue;
                }

                names[count] = name.ToUpper();
                count++;
            }

            Console.WriteLine("Registered Attendees:");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Attendee {i + 1}: {names[i]}");
            }
        }
    }

