using System;
using System.Collections.Generic;

namespace HOA_Management_System
{
    class Household
    {
        public string HouseNumber { get; set; }
        public string OwnerName { get; set; }
        public int NumberOfResidents { get; set; }
        public string ContactNumber { get; set; }
    }

    class Program
    {
        static List<Household> households = new List<Household>();

        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                ShowHeader(" HOMEOWNERS ASSOCIATION MANAGEMENT SYSTEM");
                Console.WriteLine("[1]  Add New Household");
                Console.WriteLine("[2]  View All Households");
                Console.WriteLine("[3]  Search Household by House Number");
                Console.WriteLine("[4]  Display Total Number of Households");
                Console.WriteLine("[5]  Display Total Number of Residents");
                Console.WriteLine("[6]  Exit");
                Console.WriteLine("────────────────────────────────────────────");
                Console.Write(" Enter your choice: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddHousehold();
                        break;
                    case "2":
                        ViewAllHouseholds();
                        break;
                    case "3":
                        SearchHouseholdByNumber();
                        break;
                    case "4":
                        DisplayTotalHouseholds();
                        break;
                    case "5":
                        DisplayTotalResidents();
                        break;
                    case "6":
                        exit = true;
                        ShowFooter(" Thank you for using the HOA Management System!");
                        break;
                    default:
                        ShowFooter(" Invalid choice. Please enter a number from 1 to 6.");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine();
                    Console.Write("Press any key to return to the main menu...");
                    Console.ReadKey();
                }
            }
        }

        static void AddHousehold()
        {
            Console.Clear();
            ShowHeader(" ADD NEW HOUSEHOLD");

            Household household = new Household();

            Console.Write(" House Number: ");
            household.HouseNumber = Console.ReadLine();

            Console.Write(" Owner Name: ");
            household.OwnerName = Console.ReadLine();

            // Validate number of residents
            int residents;
            while (true)
            {
                Console.Write(" Number of Residents: ");
                if (int.TryParse(Console.ReadLine(), out residents) && residents > 0)
                {
                    household.NumberOfResidents = residents;
                    break;
                }
                else
                {
                    Console.WriteLine(" Please enter a valid positive number.");
                }
            }

            // Validate contact number (exactly 11 digits)
            string contact;
            while (true)
            {
                Console.Write(" Contact Number (11 digits): ");
                contact = Console.ReadLine();

                if (contact.Length == 11 && long.TryParse(contact, out _))
                {
                    household.ContactNumber = contact;
                    break;
                }
                else
                {
                    Console.WriteLine(" Invalid. Contact number must be 11 digits and contain numbers only.");
                }
            }

            households.Add(household);
            ShowFooter(" Household added successfully!");
        }

        static void ViewAllHouseholds()
        {
            Console.Clear();
            ShowHeader(" ALL REGISTERED HOUSEHOLDS");

            if (households.Count == 0)
            {
                ShowFooter("No households have been registered yet.");
                return;
            }

            Console.WriteLine("{0,-12} | {1,-20} | {2,-10} | {3,-15}", "House No.", "Owner Name", "Residents", "Contact No.");
            Console.WriteLine(new string('-', 65));

            foreach (var h in households)
            {
                Console.WriteLine("{0,-12} | {1,-20} | {2,-10} | {3,-15}",
                    h.HouseNumber, h.OwnerName, h.NumberOfResidents, h.ContactNumber);
            }

            Console.WriteLine("────────────────────────────────────────────");
            Console.WriteLine($"Total Households: {households.Count}");
        }

        static void SearchHouseholdByNumber()
        {
            Console.Clear();
            ShowHeader(" SEARCH HOUSEHOLD");

            Console.Write("Enter House Number: ");
            string search = Console.ReadLine();

            var found = households.Find(h => h.HouseNumber.Equals(search, StringComparison.OrdinalIgnoreCase));

            Console.WriteLine();

            if (found != null)
            {
                Console.WriteLine(" Household Found!");
                Console.WriteLine($" House Number     : {found.HouseNumber}");
                Console.WriteLine($" Owner Name       : {found.OwnerName}");
                Console.WriteLine($" Number of Residents: {found.NumberOfResidents}");
                Console.WriteLine($" Contact Number   : {found.ContactNumber}");
            }
            else
            {
                ShowFooter(" No household found with that number.");
            }
        }

        static void DisplayTotalHouseholds()
        {
            Console.Clear();
            ShowHeader(" TOTAL NUMBER OF HOUSEHOLDS");
            Console.WriteLine($"  Total Households Registered: {households.Count}");
        }

        static void DisplayTotalResidents()
        {
            Console.Clear();
            ShowHeader(" TOTAL NUMBER OF RESIDENTS");

            int totalResidents = 0;
            foreach (var h in households)
            {
                totalResidents += h.NumberOfResidents;
            }

            Console.WriteLine($" Total Residents Across All Households: {totalResidents}");
        }

        // Helper Methods
        static void ShowHeader(string title)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine($" {title}");
            Console.WriteLine("==============================================");
            Console.WriteLine();
        }

        static void ShowFooter(string message)
        {
            Console.WriteLine();
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine(message);
            Console.WriteLine("----------------------------------------------");
        }
    }
}
