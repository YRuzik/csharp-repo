using DeanSystem.Core.Models;
using DeanSystem.Core.Services;
using DeanSystem.Core.Logging;
using DeanSystem.Infrastructure.Repositories;
using System;
using System.Collections.Generic;  // Добавить эту директиву
using System.Linq;

namespace DeanSystem.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ILoggerManager _logger;

        public StudentService(IStudentRepository studentRepository, ILoggerManager logger)
        {
            _studentRepository = studentRepository;
            _logger = logger;
            _logger.LogInfo("StudentService инициализирован");
        }

        public Student GetStudentById(int id)
        {
            _logger.LogMethodCall(nameof(GetStudentById), $"id={id}");
            
            try
            {
                var student = _studentRepository.GetById(id);
                if (student == null)
                {
                    _logger.LogWarn($"Студент с ID {id} не найден");
                    return null;
                }

                _logger.LogDebug($"Найден студент: {student.LastName} {student.FirstName}");
                return student;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении студента с ID {id}: {ex.Message}");
                throw;
            }
        }

public void AddStudent(Student student)
{
    _logger.LogMethodCall(nameof(AddStudent), 
        $"Добавление: {student?.LastName} {student?.FirstName}, Зач. кн.: {student?.RecordBookNumber}");

            try
            {
                if (student == null)
                {
                    _logger.LogError("Попытка добавить null студента");
                    throw new ArgumentNullException(nameof(student));
                }

                if (string.IsNullOrWhiteSpace(student.FirstName) || string.IsNullOrWhiteSpace(student.LastName))
                {
                    _logger.LogError("Неверные данные студента: отсутствует имя или фамилия");
                    throw new ArgumentException("Имя и фамилия студента обязательны");
                }

                _studentRepository.Add(student);
                _logger.LogInfo($"Студент успешно добавлен: {student.LastName} {student.FirstName} (ID: {student.Id})");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при добавлении студента: {ex.Message}");
                throw;
            }
        }
        public void UpdateStudent(Student student)
        {
            _logger.LogMethodCall(nameof(UpdateStudent), $"id={student.Id}");
            
            try
            {
                if (!_studentRepository.Exists(student.Id))
                {
                    _logger.LogWarn($"Попытка обновления несуществующего студента с ID {student.Id}");
                    throw new ArgumentException($"Студент с ID {student.Id} не найден");
                }

                _studentRepository.Update(student);
                _logger.LogInfo($"Студент с ID {student.Id} успешно обновлен");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при обновлении студента с ID {student.Id}: {ex.Message}");
                throw;
            }
        }

        public void DeleteStudent(int id)
        {
            _logger.LogMethodCall(nameof(DeleteStudent), $"id={id}");
            
            try
            {
                if (!_studentRepository.Exists(id))
                {
                    _logger.LogWarn($"Попытка удаления несуществующего студента с ID {id}");
                    return;
                }

                _studentRepository.Delete(id);
                _logger.LogInfo($"Студент с ID {id} успешно удален");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при удалении студента с ID {id}: {ex.Message}");
                throw;
            }
        }

        public IEnumerable<Student> GetAllStudents()
        {
            _logger.LogMethodCall(nameof(GetAllStudents));
            
            try
            {
                var students = _studentRepository.GetAll().ToList();
                _logger.LogDebug($"Получено {students.Count} студентов");
                return students;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении всех студентов: {ex.Message}");
                throw;
            }
        }

        public IEnumerable<Student> GetStudentsByGroup(int groupId)
        {
            _logger.LogMethodCall(nameof(GetStudentsByGroup), $"groupId={groupId}");
            
            try
            {
                var students = _studentRepository.GetByGroupId(groupId).ToList();
                _logger.LogDebug($"Получено {students.Count} студентов для группы ID {groupId}");
                return students;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Ошибка при получении студентов группы {groupId}: {ex.Message}");
                throw;
            }
        }
    }
}
