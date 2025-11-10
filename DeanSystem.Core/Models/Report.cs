using System;

namespace DeanSystem.Core.Models
{
    public class Report
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime GeneratedDate { get; set; } = DateTime.Now;
        public string ReportType { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"Отчет для {GroupName} ({ReportType}) - {GeneratedDate:dd.MM.yyyy HH:mm}";
        }
    }
}
