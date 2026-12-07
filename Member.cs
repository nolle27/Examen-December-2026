using System;

namespace SportsClubManagement
{
    public class Member
    {
        public string Name { get; set; } 
        public int Age { get; set; }
        public string Sport { get; set; }
        public int TrainingCount { get; set; }
        public bool FeePaid { get; set; }
        public Member(string name, int age, string sport, int trainingCount, bool feePaid)
        {
            Name = name;
            Age = age;
            Sport = sport;
            TrainingCount = trainingCount;
            FeePaid = feePaid;
        }
        public override string ToString()
        {
            string paidText = FeePaid ? "Yes" : "No";
            return $"Name: {Name,-10} | Age: {Age,-3} | Sport: {Sport,-10} | Trainings: {TrainingCount,-3} | Fee Paid: {paidText}";
        }
    }
}