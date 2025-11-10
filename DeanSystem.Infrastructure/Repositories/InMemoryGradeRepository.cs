using DeanSystem.Core.Models;
using DeanSystem.Core.Logging;
using System;
using System.Collections.Generic;  // Добавить эту директиву
using System.Linq;

namespace DeanSystem.Infrastructure.Repositories
{
    public class InMemoryGradeRepository : IGradeRepository
    {
        private readonly List<Grade> _grades;
        private readonly ILoggerManager _logger;
        private int _nextId = 1;

        public InMemoryGradeRepository(ILoggerManager logger)
        {
            _logger = logger;
            _grades = new List<Grade>();
            InitializeTestData();
            _logger.LogInfo("InMemoryGradeRepository инициализирован с тестовыми данными");
        }

        private void InitializeTestData()
        {
            Add(new Grade { StudentId = 1, DisciplineId = 1, Value = "5", Date = DateTime.Now.AddDays(-10) });
            Add(new Grade { StudentId = 1, DisciplineId = 2, Value = "4", Date = DateTime.Now.AddDays(-5) });
            Add(new Grade { StudentId = 2, DisciplineId = 1, Value = "4", Date = DateTime.Now.AddDays(-8) });
        }

        public void Add(Grade grade)
        {
            _logger.LogMethodCall(nameof(Add), $"Студент ID={grade.StudentId}, Оценка={grade.Value}");
            grade.Id = _nextId++;
            _grades.Add(grade);
            _logger.LogDebug($"Оценка добавлена с ID: {grade.Id}");
        }

        public IEnumerable<Grade> GetByStudentId(int studentId)
        {
            _logger.LogMethodCall(nameof(GetByStudentId), $"studentId={studentId}");
            return _grades.Where(g => g.StudentId == studentId).ToList();
        }

        public IEnumerable<Grade> GetByDisciplineId(int disciplineId)
        {
            _logger.LogMethodCall(nameof(GetByDisciplineId), $"disciplineId={disciplineId}");
            return _grades.Where(g => g.DisciplineId == disciplineId).ToList();
        }
    }

    public interface IGradeRepository
    {
        void Add(Grade grade);
        IEnumerable<Grade> GetByStudentId(int studentId);
        IEnumerable<Grade> GetByDisciplineId(int disciplineId);
    }
}
