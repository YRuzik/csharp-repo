using DeanSystem.Core.Models;
using DeanSystem.Core.Services;
using DeanSystem.Core.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DeanSystem.Services.Implementations
{
    public class ReportService : IReportService
    {
        private readonly ILoggerManager _logger;
        private readonly IStudentService _studentService;
        private readonly IGradeService _gradeService;

        public ReportService(ILoggerManager logger, IStudentService studentService, IGradeService gradeService)
        {
            _logger = logger;
            _studentService = studentService;
            _gradeService = gradeService;
            _logger.LogInfo("ReportService инициализирован");
        }

        public List<Report> GenerateReportsForAllGroupsSequential(List<Group> groups)
        {
            _logger.LogInfo("=== ПОСЛЕДОВАТЕЛЬНАЯ ГЕНЕРАЦИЯ ОТЧЕТОВ ===");
            var sw = System.Diagnostics.Stopwatch.StartNew();

            var reports = new List<Report>();
            
            foreach (var group in groups)
            {
                _logger.LogDebug($"Генерация отчета для группы: {group.Name}");
                
                Thread.Sleep(200);
                
                var report = new Report 
                { 
                    GroupName = group.Name, 
                    Content = $"Полный отчет по успеваемости группы {group.Name}. Специализация: {group.Specialization}",
                    ReportType = "Performance"
                };
                
                reports.Add(report);
                _logger.LogDebug($"Отчет для {group.Name} сгенерирован");
            }

            sw.Stop();
            _logger.LogInfo($"✅ ПОСЛЕДОВАТЕЛЬНАЯ генерация завершена. Время: {sw.ElapsedMilliseconds} ms. Сгенерировано отчетов: {reports.Count}");
            
            return reports;
        }

        public List<Report> GenerateReportsForAllGroupsParallel(List<Group> groups)
        {
            _logger.LogInfo("=== ПАРАЛЛЕЛЬНАЯ ГЕНЕРАЦИЯ ОТЧЕТОВ (Parallel.ForEach) ===");
            var sw = System.Diagnostics.Stopwatch.StartNew();

            var reports = new System.Collections.Concurrent.ConcurrentBag<Report>();
            
            Parallel.ForEach(groups, group =>
            {
                _logger.LogDebug($"Генерация отчета для группы: {group.Name} в потоке {Thread.CurrentThread.ManagedThreadId}");
                
                Thread.Sleep(200);
                
                var report = new Report 
                { 
                    GroupName = group.Name, 
                    Content = $"Полный отчет по успеваемости группы {group.Name}. Специализация: {group.Specialization}",
                    ReportType = "Performance"
                };
                
                reports.Add(report);
                _logger.LogDebug($"Отчет для {group.Name} сгенерирован в потоке {Thread.CurrentThread.ManagedThreadId}");
            });

            sw.Stop();
            _logger.LogInfo($"✅ ПАРАЛЛЕЛЬНАЯ генерация (Parallel.ForEach) завершена. Время: {sw.ElapsedMilliseconds} ms. Сгенерировано отчетов: {reports.Count}");

            return reports.ToList();
        }

        public List<Report> GenerateReportsForAllGroupsParallelTasks(List<Group> groups)
        {
            _logger.LogInfo("=== ПАРАЛЛЕЛЬНАЯ ГЕНЕРАЦИЯ ОТЧЕТОВ (Task.WhenAll) ===");
            var sw = System.Diagnostics.Stopwatch.StartNew();

            var tasks = groups.Select(async group =>
            {
                _logger.LogDebug($"Генерация отчета для группы: {group.Name} в задаче {Task.CurrentId}");
                
                await Task.Delay(200);
                
                var report = new Report 
                { 
                    GroupName = group.Name, 
                    Content = $"Статистический отчет группы {group.Name}",
                    ReportType = "Statistics"
                };
                
                _logger.LogDebug($"Отчет для {group.Name} сгенерирован в задаче {Task.CurrentId}");
                return report;
            });

            var results = Task.WhenAll(tasks).GetAwaiter().GetResult();
            
            sw.Stop();
            _logger.LogInfo($"✅ ПАРАЛЛЕЛЬНАЯ генерация (Task.WhenAll) завершена. Время: {sw.ElapsedMilliseconds} ms. Сгенерировано отчетов: {results.Length}");

            return results.ToList();
        }

        public Report GeneratePerformanceReport(int groupId)
        {
            _logger.LogMethodCall(nameof(GeneratePerformanceReport), $"groupId={groupId}");
            
            Thread.Sleep(100);
            
            return new Report 
            { 
                GroupName = $"Группа {groupId}",
                Content = $"Отчет по успеваемости группы {groupId}",
                ReportType = "Performance"
            };
        }

        public Report GenerateStatisticsReport(int groupId)
        {
            _logger.LogMethodCall(nameof(GenerateStatisticsReport), $"groupId={groupId}");
            
            Thread.Sleep(150);
            
            return new Report 
            { 
                GroupName = $"Группа {groupId}",
                Content = $"Статистический отчет группы {groupId}",
                ReportType = "Statistics"
            };
        }

        public Report GenerateAttendanceReport(int groupId)
        {
            _logger.LogMethodCall(nameof(GenerateAttendanceReport), $"groupId={groupId}");
            
            Thread.Sleep(120);
            
            return new Report 
            { 
                GroupName = $"Группа {groupId}",
                Content = $"Отчет по посещаемости группы {groupId}",
                ReportType = "Attendance"
            };
        }
    }
}
