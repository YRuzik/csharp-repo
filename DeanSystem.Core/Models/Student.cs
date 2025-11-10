using System;

namespace DeanSystem.Core.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string RecordBookNumber { get; set; } = string.Empty;
        public int GroupId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"{LastName} {FirstName} (Зач. кн.: {RecordBookNumber})";
        }
    }
}
