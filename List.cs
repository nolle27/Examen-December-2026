using System;
using System.Collections.Generic;

namespace SportsClubManagement
{
    class List
    {
        static void Main(string[] args)
        {
            List<Member> members = new List<Member>
            {
                new Member("Emma", 17, "Tennis", 12, true),
                new Member("Lucas", 21, "Football", 8, false),
                new Member("Noah", 16, "Swimming", 15, true),
                new Member("Mila", 24, "Tennis", 5, false),
                new Member("Finn", 19, "Football", 20, true),
                new Member("Louise", 22, "Swimming", 9, true),
                new Member("Liam", 15, "Tennis", 3, false),
                new Member("Julie", 18, "Football", 14, true)
            };

            string choice = "";

            while (choice != "0")
            {
                Console.WriteLine("\n========== SPORTS CLUB MANAGEMENT ==========");
                Console.WriteLine("1. Display all members");
                Console.WriteLine("2. Add new member");
                Console.WriteLine("3. Remove member");
                Console.WriteLine("4. Search members by sport");
                Console.WriteLine("5. Edit member details");
                Console.WriteLine("6. Sort members by training count");
                Console.WriteLine("7. Display statistics");
                Console.WriteLine("8. Display members with unpaid fees");
                Console.WriteLine("9. Register trainings");
                Console.WriteLine("10. Create list of active members");
                Console.WriteLine("0. Exit program");
                Console.Write("Enter your choice: ");
                
                choice = Console.ReadLine();
                Console.WriteLine();
                
                if (choice == "1")
                {
                    DisplayAllMembers(members);
                }
                else if (choice == "2")
                {
                    AddNewMember(members);
                }
                else if (choice == "3")
                {
                    RemoveMember(members);
                }
                else if (choice == "4")
                {
                    SearchMembersBySport(members);
                }
                else if (choice == "5")
                {
                    EditMemberDetails(members);
                }
                else if (choice == "6")
                {
                    SortMembers(members);
                }
                else if (choice == "7")
                {
                    DisplayStatistics(members);
                }
                else if (choice == "8")
                {
                    DisplayUnpaidFees(members);
                }
                else if (choice == "9")
                {
                    RegisterTrainings(members);
                }
                else if (choice == "10")
                {
                    CreateActiveMembersList(members);
                }
                else if (choice == "0")
                {
                    Console.WriteLine("Program closed.");
                }
                else
                {
                    Console.WriteLine("Invalid choice. Try again.");
                }
            }
        }
        static Member FindMemberByName(List<Member> members, string name)
        {
            foreach (Member m in members)
            {
                if (m.Name.ToLower() == name.ToLower())
                {
                    return m;
                }
            }
            return null;
        }
        static void DisplayAllMembers(List<Member> members)
        {
            if (members.Count == 0)
            {
                Console.WriteLine("No members found.");
                return;
            }

            foreach (Member m in members)
            {
                Console.WriteLine(m);
            }
        }

        static void AddNewMember(List<Member> members)
        {
            Console.Write("Name: ");
            string name = Console.ReadLine();

            int age = 0;
            while (age < 6)
            {
                Console.Write("Age (at least 6): ");
                int.TryParse(Console.ReadLine(), out age);
                if (age < 6)
                {
                    Console.WriteLine("Age must be at least 6.");
                }
            }

            string sport = "";
            while (sport != "Tennis" && sport != "Football" && sport != "Swimming")
            {
                Console.Write("Sport (Tennis, Football, Swimming): ");
                string input = Console.ReadLine().ToLower();
                if (input == "tennis") sport = "Tennis";
                else if (input == "football") sport = "Football";
                else if (input == "swimming") sport = "Swimming";
                else Console.WriteLine("Choose Tennis, Football, or Swimming.");
            }

            int trainings = -1;
            while (trainings < 0)
            {
                Console.Write("Number of trainings (0 or more): ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out int number) && number >= 0)
                {
                    trainings = number;
                }
                else
                {
                    Console.WriteLine("Enter 0 or a positive number.");
                }
            }

            bool feePaid = false;
            bool validPaid = false;
            while (!validPaid)
            {
                Console.Write("Fee paid (yes/no): ");
                string input = Console.ReadLine().ToLower();
                if (input == "yes")
                {
                    feePaid = true;
                    validPaid = true;
                }
                else if (input == "no")
                {
                    feePaid = false;
                    validPaid = true;
                }
                else
                {
                    Console.WriteLine("Type 'yes' or 'no'.");
                }
            }

            members.Add(new Member(name, age, sport, trainings, feePaid));
            Console.WriteLine("Member added!");
        }

        static void RemoveMember(List<Member> members)
        {
            Console.Write("Name of member to remove: ");
            string name = Console.ReadLine();

            Member found = FindMemberByName(members, name);
            if (found != null)
            {
                members.Remove(found);
                Console.WriteLine("Member removed.");
            }
            else
            {
                Console.WriteLine("Member not found.");
            }
        }

        static void SearchMembersBySport(List<Member> members)
        {
            Console.Write("Sport to search for: ");
            string sport = Console.ReadLine().ToLower();

            bool foundAny = false;
            foreach (Member m in members)
            {
                if (m.Sport.ToLower() == sport)
                {
                    Console.WriteLine(m);
                    foundAny = true;
                }
            }

            if (!foundAny)
            {
                Console.WriteLine("No members found for this sport.");
            }
        }

        static void EditMemberDetails(List<Member> members)
        {
            Console.Write("Name of member to edit: ");
            string name = Console.ReadLine();

            Member found = FindMemberByName(members, name);
            if (found == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }

            Console.WriteLine("1. Name");
            Console.WriteLine("2. Age");
            Console.WriteLine("3. Sport");
            Console.WriteLine("4. Training count");
            Console.WriteLine("5. Fee paid");
            Console.Write("What do you want to edit? ");
            string editChoice = Console.ReadLine();

            if (editChoice == "1")
            {
                Console.Write("New name: ");
                found.Name = Console.ReadLine();
            }
            else if (editChoice == "2")
            {
                Console.Write("New age: ");
                found.Age = int.Parse(Console.ReadLine());
            }
            else if (editChoice == "3")
            {
                Console.Write("New sport: ");
                found.Sport = Console.ReadLine();
            }
            else if (editChoice == "4")
            {
                Console.Write("New training count: ");
                found.TrainingCount = int.Parse(Console.ReadLine());
            }
            else if (editChoice == "5")
            {
                Console.Write("Fee paid (yes/no): ");
                found.FeePaid = Console.ReadLine().ToLower() == "yes";
            }
            else
            {
                Console.WriteLine("Invalid option.");
            }
        }

        static void SortMembers(List<Member> members)
        {
            for (int i = 0; i < members.Count - 1; i++)
            {
                for (int j = i + 1; j < members.Count; j++)
                {
                    if (members[j].TrainingCount < members[i].TrainingCount)
                    {
                        Member temp = members[i];
                        members[i] = members[j];
                        members[j] = temp;
                    }
                }
            }

            Console.WriteLine("Sorted from fewest to most trainings:");
            DisplayAllMembers(members);
        }

        static void DisplayStatistics(List<Member> members)
        {
            if (members.Count == 0)
            {
                Console.WriteLine("No members available.");
                return;
            }

            int totalTrainings = 0;
            int totalAge = 0;
            int paidCount = 0;
            int unpaidCount = 0;
            Member fewestMember = members[0];

            foreach (Member m in members)
            {
                totalTrainings += m.TrainingCount;
                totalAge += m.Age;

                if (m.FeePaid) paidCount++;
                else unpaidCount++;

                if (m.TrainingCount < fewestMember.TrainingCount)
                {
                    fewestMember = m;
                }
            }
            double averageAge = (double)totalAge / members.Count;

            Console.WriteLine($"Total members: {members.Count}");
            Console.WriteLine($"Average age: {averageAge:F1}");
            Console.WriteLine($"Total trainings: {totalTrainings}");
            Console.WriteLine($"Fewest trainings: {fewestMember.Name} ({fewestMember.TrainingCount})");
            Console.WriteLine($"Paid fees: {paidCount}");
            Console.WriteLine($"Unpaid fees: {unpaidCount}");
        }
        static void DisplayUnpaidFees(List<Member> members)
        {
            int count = 0;
            foreach (Member m in members)
            {
                if (!m.FeePaid)
                {
                    Console.WriteLine(m);
                    count++;
                }
            }
            Console.WriteLine($"Total members with unpaid fees: {count}");
        }
        static void RegisterTrainings(List<Member> members)
        {
            Console.Write("Name of member: ");
            string name = Console.ReadLine();

            Member found = FindMemberByName(members, name);
            if (found == null)
            {
                Console.WriteLine("Member not found.");
                return;
            }
            Console.Write("How many trainings to add? ");
            if (int.TryParse(Console.ReadLine(), out int added) && added > 0)
            {
                found.TrainingCount += added;
                Console.WriteLine($"New total for {found.Name}: {found.TrainingCount}");
            }
            else
            {
                Console.WriteLine("Number must be greater than 0.");
            }
        }
        static void CreateActiveMembersList(List<Member> members)
        {
            List<Member> activeMembers = new List<Member>();

            foreach (Member m in members)
            {
                if (m.TrainingCount >= 10)
                {
                    activeMembers.Add(m);
                }
            }
            Console.WriteLine("Active members (10+ trainings):");
            foreach (Member m in activeMembers)
            {
                Console.WriteLine(m);
            }
            double percentage = members.Count > 0 ? (double)activeMembers.Count / members.Count * 100 : 0;
            Console.WriteLine($"Percentage active: {percentage:F1}%");
        }
    }
}