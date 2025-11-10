using System;

namespace DeanSystem.Core.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public int Year { get; set; } = DateTime.Now.Year;

        public override string ToString()
        {
            return $"{Name} - {Specialization} ({Year} год)";
        }
    }
}
