using DeanSystem.Core.Models;
using DeanSystem.Core.Logging;
using System;
using System.Collections.Generic;  // Добавить эту директиву
using System.Linq;

namespace DeanSystem.Infrastructure.Repositories
{
    public class InMemoryStudentRepository : IStudentRepository
    {
        private readonly List<Student> _students;
        private readonly ILoggerManager _logger;
        private int _nextId = 1;

        public InMemoryStudentRepository(ILoggerManager logger)
        {
            _logger = logger;
            _students = new List<Student>();
            
            // Добавляем тестовые данные
            InitializeTestData();
            _logger.LogInfo("InMemoryStudentRepository инициализирован с тестовыми данными");
        }

        private void InitializeTestData()
        {
            Add(new Student { FirstName = "Иван", LastName = "Иванов", RecordBookNumber = "2024001", GroupId = 1 });
            Add(new Student { FirstName = "Петр", LastName = "Петров", RecordBookNumber = "2024002", GroupId = 1 });
            Add(new Student { FirstName = "Мария", LastName = "Сидорова", RecordBookNumber = "2024003", GroupId = 2 });
        }

        public Student GetById(int id)
        {
            _logger.LogMethodCall(nameof(GetById), $"id={id}");
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public IEnumerable<Student> GetAll()
        {
            _logger.LogMethodCall(nameof(GetAll));
            return _students.ToList();
        }

        public void Add(Student student)
        {
            _logger.LogMethodCall(nameof(Add), $"Студент: {student.LastName} {student.FirstName}");
            student.Id = _nextId++;
            _students.Add(student);
            _logger.LogDebug($"Студент добавлен с ID: {student.Id}");
        }

        public void Update(Student student)
        {
            _logger.LogMethodCall(nameof(Update), $"id={student.Id}");
            var existingStudent = GetById(student.Id);
            if (existingStudent != null)
            {
                existingStudent.FirstName = student.FirstName;
                existingStudent.LastName = student.LastName;
                existingStudent.RecordBookNumber = student.RecordBookNumber;
                existingStudent.GroupId = student.GroupId;
                _logger.LogDebug($"Студент с ID {student.Id} обновлен");
            }
            else
            {
                _logger.LogWarn($"Попытка обновления несуществующего студента с ID {student.Id}");
            }
        }

        public void Delete(int id)
        {
            _logger.LogMethodCall(nameof(Delete), $"id={id}");
            var student = GetById(id);
            if (student != null)
            {
                _students.Remove(student);
                _logger.LogDebug($"Студент с ID {id} удален");
            }
            else
            {
                _logger.LogWarn($"Попытка удаления несуществующего студента с ID {id}");
            }
        }

        public IEnumerable<Student> GetByGroupId(int groupId)
        {
            _logger.LogMethodCall(nameof(GetByGroupId), $"groupId={groupId}");
            return _students.Where(s => s.GroupId == groupId).ToList();
        }

        public bool Exists(int id)
        {
            return _students.Any(s => s.Id == id);
        }
    }
}
