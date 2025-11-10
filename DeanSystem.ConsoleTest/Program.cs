using DeanSystem.Core.Models;
using DeanSystem.Core.Services;
using DeanSystem.Core.Logging;
using DeanSystem.Infrastructure.Repositories;
using DeanSystem.Services.Implementations;
using log4net;
using log4net.Config;
using System;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;  
using System.Threading.Tasks;      
using System.Threading;            

namespace DeanSystem.ConsoleTest
{
    class Program
    {
        private static ILoggerManager _logger;
        private static IStudentService _studentService;
        private static IGradeService _gradeService;
        private static IReportService _reportService;  

        static void Main(string[] args)
        {
            try
            {
                InitializeApplication();
                DemonstrateFunctionality();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
                _logger?.LogError($"Критическая ошибка: {ex}");
            }
            finally
            {
                _logger?.LogInfo("Приложение завершило работу");
                Console.WriteLine("Нажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }

        private static void InitializeApplication()
        {
            // Настройка log4net
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));
            
            _logger = new LoggerManager();
            _logger.LogInfo("=========================================");
            _logger.LogInfo("    ИС ДЕКАНАТ - Запуск приложения");
            _logger.LogInfo("=========================================");

            // Инициализация репозиториев и сервисов
            _logger.LogInfo("Инициализация зависимостей...");
            
            var studentRepository = new InMemoryStudentRepository(_logger);
            var gradeRepository = new InMemoryGradeRepository(_logger);
            
            _studentService = new StudentService(studentRepository, _logger);
            _gradeService = new GradeService(gradeRepository, studentRepository, _logger);
            _reportService = new ReportService(_logger, _studentService, _gradeService);  

            _logger.LogInfo("Все зависимости успешно инициализированы");
        }

        private static void DemonstrateFunctionality()
        {
            _logger.LogInfo("Начало демонстрации функциональности");

            DemonstrateStudentOperations();
            DemonstrateGradeOperations();
            DemonstrateComplexOperations();
            DemonstrateParallelism();

            _logger.LogInfo("Демонстрация функциональности завершена");
        }

        private static void DemonstrateStudentOperations()
        {
            _logger.LogInfo("=== ДЕМОНСТРАЦИЯ ОПЕРАЦИЙ СО СТУДЕНТАМИ ===");

            _logger.LogInfo("1. Получение списка всех студентов:");
            var allStudents = _studentService.GetAllStudents();
            foreach (var student in allStudents)
            {
                Console.WriteLine($"   - {student}");
            }

            _logger.LogInfo("2. Добавление нового студента:");
            var newStudent = new Student
            {
                FirstName = "Анна",
                LastName = "Козлова", 
                RecordBookNumber = "2024004",
                GroupId = 2
            };
            _studentService.AddStudent(newStudent);

            _logger.LogInfo("3. Поиск студента по ID:");
            var foundStudent = _studentService.GetStudentById(1);
            if (foundStudent != null)
            {
                Console.WriteLine($"   Найден: {foundStudent}");
            }

            _logger.LogInfo("4. Студенты группы 1:");
            var groupStudents = _studentService.GetStudentsByGroup(1);
            foreach (var student in groupStudents)
            {
                Console.WriteLine($"   - {student}");
            }
        }

        private static void DemonstrateGradeOperations()
        {
            _logger.LogInfo("=== ДЕМОНСТРАЦИЯ ОПЕРАЦИЙ С ОЦЕНКАМИ ===");

            _logger.LogInfo("1. Добавление новой оценки:");
            var newGrade = new Grade
            {
                StudentId = 1,
                DisciplineId = 3,
                Value = "5",
                Date = DateTime.Now
            };
            _gradeService.AddGrade(newGrade);

            _logger.LogInfo("2. Оценки студента ID 1:");
            var studentGrades = _gradeService.GetGradesForStudent(1);
            foreach (var grade in studentGrades)
            {
                Console.WriteLine($"   - Дисциплина {grade.DisciplineId}: {grade.Value} ({grade.Date:dd.MM.yyyy})");
            }

            _logger.LogInfo("3. Расчет среднего балла:");
            var average = _gradeService.CalculateAverageGrade(1);
            Console.WriteLine($"   Средний балл студента ID 1: {average:F2}");
        }

        private static void DemonstrateComplexOperations()
        {
            _logger.LogInfo("=== КОМПЛЕКСНЫЕ ОПЕРАЦИИ ===");

            _logger.LogInfo("1. Демонстрация обработки ошибок:");
            
            try
            {
                var invalidGrade = new Grade
                {
                    StudentId = 999, 
                    DisciplineId = 1,
                    Value = "5"
                };
                _gradeService.AddGrade(invalidGrade);
            }
            catch (Exception ex)
            {
                _logger.LogError($"   Ожидаемая ошибка: {ex.Message}");
            }

            try
            {
                var invalidStudent = new Student
                {
                    FirstName = "", 
                    LastName = "Тестов"
                };
                _studentService.AddStudent(invalidStudent);
            }
            catch (Exception ex)
            {
                _logger.LogError($"   Ожидаемая ошибка: {ex.Message}");
            }

            _logger.LogInfo("2. Массовые операции:");
            for (int i = 0; i < 3; i++)
            {
                var massStudent = new Student
                {
                    FirstName = $"Массовый_{i}",
                    LastName = "Студент",
                    RecordBookNumber = $"202500{i}",
                    GroupId = 1
                };
                _studentService.AddStudent(massStudent);
            }

            var allStudents = _studentService.GetAllStudents();
            _logger.LogInfo($"   Всего студентов в системе: {allStudents.Count()}");

            _logger.LogInfo("=========================================");
        }

        private static void DemonstrateParallelism()
        {
            _logger.LogInfo("=== ДЕМОНСТРАЦИЯ ПАРАЛЛЕЛИЗМА И СРАВНЕНИЕ БЫСТРОДЕЙСТВИЯ ===");

            var groups = new List<Group>();
            for (int i = 1; i <= 10; i++)
            {
                groups.Add(new Group 
                { 
                    Id = i, 
                    Name = $"Группа-{i:D2}", 
                    Specialization = $"Специальность-{i}",
                    Year = 2024
                });
            }

            _logger.LogInfo($"Создано {groups.Count} тестовых групп для сравнения");

            _logger.LogInfo("\n--- ТЕСТ 1: Последовательная генерация отчетов ---");
            var sequentialReports = _reportService.GenerateReportsForAllGroupsSequential(groups);
            
            _logger.LogInfo("\n--- ТЕСТ 2: Параллельная генерация (Parallel.ForEach) ---");
            var parallelReports = _reportService.GenerateReportsForAllGroupsParallel(groups);

            try
            {
                _logger.LogInfo("\n--- ТЕСТ 3: Параллельная генерация (Task.WhenAll) ---");
                var methodInfo = typeof(ReportService).GetMethod("GenerateReportsForAllGroupsParallelTasks");
                if (methodInfo != null)
                {
                    var parallelTasksReports = methodInfo.Invoke(_reportService, new object[] { groups }) as List<Report>;
                    _logger.LogInfo($"Task.WhenAll сгенерировано отчетов: {parallelTasksReports?.Count ?? 0}");
                }
                else
                {
                    _logger.LogInfo("Метод GenerateReportsForAllGroupsParallelTasks не найден, пропускаем тест");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при вызове Task.WhenAll: {ex.Message}");
            }

            _logger.LogInfo("\n=== РЕЗУЛЬТАТЫ СРАВНЕНИЯ ===");
            _logger.LogInfo($"Всего сгенерировано отчетов:");
            _logger.LogInfo($"- Последовательно: {sequentialReports.Count}");
            _logger.LogInfo($"- Parallel.ForEach: {parallelReports.Count}");

            _logger.LogInfo("\n--- ДЕМОНСТРАЦИЯ РАЗНЫХ ТИПОВ ОТЧЕТОВ ---");
            
            var performanceReport = _reportService.GeneratePerformanceReport(1);
            var statisticsReport = _reportService.GenerateStatisticsReport(1);
            var attendanceReport = _reportService.GenerateAttendanceReport(1);

            _logger.LogInfo($"Отчет по успеваемости: {performanceReport}");
            _logger.LogInfo($"Статистический отчет: {statisticsReport}");
            _logger.LogInfo($"Отчет по посещаемости: {attendanceReport}");

            DemonstrateMassiveReportGeneration();
        }

        private static void DemonstrateMassiveReportGeneration()
        {
            _logger.LogInfo("\n=== МАССОВАЯ ГЕНЕРАЦИЯ РАЗНЫХ ТИПОВ ОТЧЕТОВ ===");

            var groups = new List<Group>();
            for (int i = 1; i <= 15; i++)
            {
                groups.Add(new Group 
                { 
                    Id = i, 
                    Name = $"Масс-Группа-{i:D2}", 
                    Specialization = "Массовая спец.",
                    Year = 2024
                });
            }

            _logger.LogInfo($"Массовая генерация для {groups.Count} групп...");

            var sequentialSw = System.Diagnostics.Stopwatch.StartNew();
            var sequentialResults = new List<Report>();
            foreach (var group in groups)
            {
                sequentialResults.Add(_reportService.GeneratePerformanceReport(group.Id));
                sequentialResults.Add(_reportService.GenerateStatisticsReport(group.Id));
                sequentialResults.Add(_reportService.GenerateAttendanceReport(group.Id));
            }
            sequentialSw.Stop();

            var parallelSw = System.Diagnostics.Stopwatch.StartNew();
            var parallelResults = new System.Collections.Concurrent.ConcurrentBag<Report>();
            
            System.Threading.Tasks.Parallel.ForEach(groups, group =>
            {
                parallelResults.Add(_reportService.GeneratePerformanceReport(group.Id));
                parallelResults.Add(_reportService.GenerateStatisticsReport(group.Id));
                parallelResults.Add(_reportService.GenerateAttendanceReport(group.Id));
            });
            parallelSw.Stop();

            _logger.LogInfo("=== ИТОГИ МАССОВОЙ ГЕНЕРАЦИИ ===");
            _logger.LogInfo($"Последовательная обработка:");
            _logger.LogInfo($"- Время: {sequentialSw.ElapsedMilliseconds} ms");
            _logger.LogInfo($"- Отчетов: {sequentialResults.Count}");
            
            _logger.LogInfo($"Параллельная обработка (Parallel.ForEach):");
            _logger.LogInfo($"- Время: {parallelSw.ElapsedMilliseconds} ms");
            _logger.LogInfo($"- Отчетов: {parallelResults.Count}");

            var speedup = (double)sequentialSw.ElapsedMilliseconds / parallelSw.ElapsedMilliseconds;
            _logger.LogInfo($"⚡ УСКОРЕНИЕ: {speedup:F2}x");

            if (speedup > 1.5)
            {
                _logger.LogInfo("🎉 Параллельная версия показывает значительное ускорение!");
            }
            else if (speedup > 1.0)
            {
                _logger.LogInfo("✅ Параллельная версия быстрее последовательной");
            }
            else
            {
                _logger.LogInfo("⚠️  Параллельная версия не показывает преимущества (возможно, мало данных)");
            }
        }
    }
}
