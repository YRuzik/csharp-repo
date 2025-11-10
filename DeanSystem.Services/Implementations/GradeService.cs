using DeanSystem.Core.Models;
using DeanSystem.Core.Services;
using DeanSystem.Core.Logging;
using DeanSystem.Infrastructure.Repositories;
using System;
using System.Collections.Generic;  // Добавить эту директиву
using System.Linq;

namespace DeanSystem.Services.Implementations
{
    public class GradeService : IGradeService
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ILoggerManager _logger;

        public GradeService(IGradeRepository gradeRepository, IStudentRepository studentRepository, ILoggerManager logger)
        {
            _gradeRepository = gradeRepository;
            _studentRepository = studentRepository;
            _logger = logger;
            _logger.LogInfo("GradeService инициализирован");
        }

        public void AddGrade(Grade grade)
        {
            _logger.LogMethodCall(nameof(AddGrade), 
                $"Студент ID={grade.StudentId}, Дисциплина ID={grade.DisciplineId}, Оценка={grade.Value}");

            try
            {
                // Проверяем существование студента
                if (!_studentRepository.Exists(grade.StudentId))
                {
                    _logger.LogError($"Попытка добавить оценку для несуществующего студента с ID {grade.StudentId}");
                    throw new ArgumentException($"Студент с ID {grade.StudentId} не найден");
                }

                // Валидация оценки
                if (!IsValidGrade(grade.Value))
                {
                    _logger.LogError($"Неверное значение оценки: {grade.Value}");
                    throw new ArgumentException($"Неверное значение оценки: {grade.Value}");
                }

                _gradeRepository.Add(grade);
                _logger.LogInfo($"Оценка успешно добавлена для студента ID {grade.StudentId}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при добавлении оценки: {ex.Message}");
                throw;
            }
        }

        public void UpdateGrade(Grade grade)
        {
            _logger.LogMethodCall(nameof(UpdateGrade), $"id={grade.Id}");
            // Реализация обновления оценки
            _logger.LogInfo($"Оценка с ID {grade.Id} обновлена");
        }

        public IEnumerable<Grade> GetGradesForStudent(int studentId)
        {
            _logger.LogMethodCall(nameof(GetGradesForStudent), $"studentId={studentId}");
            
            try
            {
                var grades = _gradeRepository.GetByStudentId(studentId).ToList();
                _logger.LogDebug($"Получено {grades.Count} оценок для студента ID {studentId}");
                return grades;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении оценок студента {studentId}: {ex.Message}");
                throw;
            }
        }

        public IEnumerable<Grade> GetGradesForDiscipline(int disciplineId)
        {
            _logger.LogMethodCall(nameof(GetGradesForDiscipline), $"disciplineId={disciplineId}");
            
            try
            {
                var grades = _gradeRepository.GetByDisciplineId(disciplineId).ToList();
                _logger.LogDebug($"Получено {grades.Count} оценок для дисциплины ID {disciplineId}");
                return grades;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении оценок дисциплины {disciplineId}: {ex.Message}");
                throw;
            }
        }

        public double CalculateAverageGrade(int studentId)
        {
            _logger.LogMethodCall(nameof(CalculateAverageGrade), $"studentId={studentId}");
            
            try
            {
                var grades = GetGradesForStudent(studentId)
                    .Where(g => int.TryParse(g.Value, out _)) // Только числовые оценки
                    .Select(g => int.Parse(g.Value))
                    .ToList();

                if (!grades.Any())
                {
                    _logger.LogDebug($"Для студента ID {studentId} нет числовых оценок");
                    return 0;
                }

                var average = grades.Average();
                _logger.LogDebug($"Средний балл студента ID {studentId}: {average:F2}");
                return average;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при расчете среднего балла студента {studentId}: {ex.Message}");
                throw;
            }
        }

        private bool IsValidGrade(string grade)
        {
            var validGrades = new[] { "2", "3", "4", "5", "Зачет", "Незачет" };
            return validGrades.Contains(grade);
        }
    }
}
