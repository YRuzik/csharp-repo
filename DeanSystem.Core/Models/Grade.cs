using System;

namespace DeanSystem.Core.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int DisciplineId { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Value { get; set; } = string.Empty; // "5", "4", "3", "Зачет", "Незачет"

        public override string ToString()
        {
            return $"{Value} от {Date:dd.MM.yyyy}";
        }
    }
}
