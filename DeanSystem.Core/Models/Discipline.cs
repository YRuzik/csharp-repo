using System;

namespace DeanSystem.Core.Models
{
    public class Discipline
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public int Hours { get; set; }
        public int Semester { get; set; }

        public override string ToString()
        {
            return $"{Code} - {Name} ({Hours} часов, {Semester} семестр)";
        }
    }
}
