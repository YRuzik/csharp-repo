using DeanSystem.Core.Models;
using DeanSystem.Core.Services;
using DeanSystem.Core.Logging;
using DeanSystem.Infrastructure.Repositories;
using DeanSystem.Services.Implementations;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DeanSystem.Tests.UnitTests
{
    [TestFixture]
    public class StudentServiceTests
    {
        private Mock<IStudentRepository> _mockStudentRepository;
        private Mock<ILoggerManager> _mockLogger;
        private StudentService _studentService;

        [SetUp]
        public void Setup()
        {
            _mockStudentRepository = new Mock<IStudentRepository>();
            _mockLogger = new Mock<ILoggerManager>();
            _studentService = new StudentService(_mockStudentRepository.Object, _mockLogger.Object);
        }

        [Test]
        public void GetStudentById_WithValidId_ReturnsStudent()
        {
            var expectedStudent = new Student { Id = 1, FirstName = "Иван", LastName = "Иванов" };
            _mockStudentRepository.Setup(repo => repo.GetById(1)).Returns(expectedStudent);

            var result = _studentService.GetStudentById(1);

            Assert.That(result, Is.EqualTo(expectedStudent));
            _mockLogger.Verify(log => log.LogMethodCall("GetStudentById", "id=1"), Times.Once);
        }

        [Test]
        public void GetStudentById_WithInvalidId_ReturnsNull()
        {
            _mockStudentRepository.Setup(repo => repo.GetById(999)).Returns((Student)null);

            var result = _studentService.GetStudentById(999);

            Assert.That(result, Is.Null);
            _mockLogger.Verify(log => log.LogWarn("Студент с ID 999 не найден"), Times.Once);
        }

        [Test]
        public void AddStudent_WithValidStudent_AddsSuccessfully()
        {
            var student = new Student { FirstName = "Петр", LastName = "Петров" };

            _studentService.AddStudent(student);

            _mockStudentRepository.Verify(repo => repo.Add(student), Times.Once);
            _mockLogger.Verify(log => log.LogInfo(It.Is<string>(s => s.Contains("успешно добавлен"))), Times.Once);
        }

        [Test]
        public void AddStudent_WithNullStudent_ThrowsException()
        {
            Assert.Throws<ArgumentNullException>(() => _studentService.AddStudent(null));
            _mockLogger.Verify(log => log.LogError("Попытка добавить null студента"), Times.Once);
        }

        [Test]
        public void AddStudent_WithEmptyFirstName_ThrowsArgumentException()
        {
            var invalidStudent = new Student { FirstName = "", LastName = "Тестов" };

            Assert.Throws<ArgumentException>(() => _studentService.AddStudent(invalidStudent));
            _mockLogger.Verify(log => log.LogError("Неверные данные студента: отсутствует имя или фамилия"), Times.Once);
        }

        [Test]
        public void GetAllStudents_ReturnsAllStudents()
        {
            var students = new List<Student>
            {
                new Student { Id = 1, FirstName = "Иван", LastName = "Иванов" },
                new Student { Id = 2, FirstName = "Петр", LastName = "Петров" }
            };
            _mockStudentRepository.Setup(repo => repo.GetAll()).Returns(students);

            var result = _studentService.GetAllStudents();

            Assert.That(result.Count(), Is.EqualTo(2));
            _mockLogger.Verify(log => log.LogMethodCall("GetAllStudents", It.IsAny<string>()), Times.Once);
        }

        [Test]
        public void GetStudentsByGroup_ReturnsFilteredStudents()
        {
            var students = new List<Student>
            {
                new Student { Id = 1, FirstName = "Иван", LastName = "Иванов", GroupId = 1 },
                new Student { Id = 2, FirstName = "Петр", LastName = "Петров", GroupId = 1 },
                new Student { Id = 3, FirstName = "Мария", LastName = "Сидорова", GroupId = 2 }
            };
            _mockStudentRepository.Setup(repo => repo.GetByGroupId(1))
                .Returns(students.Where(s => s.GroupId == 1).ToList());

            var result = _studentService.GetStudentsByGroup(1);

            Assert.That(result.Count(), Is.EqualTo(2));
            _mockLogger.Verify(log => log.LogMethodCall("GetStudentsByGroup", "groupId=1"), Times.Once);
        }

        [Test]
        public void UpdateStudent_WithValidStudent_UpdatesSuccessfully()
        {
            var student = new Student { Id = 1, FirstName = "Иван", LastName = "Иванов" };
            _mockStudentRepository.Setup(repo => repo.Exists(1)).Returns(true);

            _studentService.UpdateStudent(student);

            _mockStudentRepository.Verify(repo => repo.Update(student), Times.Once);
            _mockLogger.Verify(log => log.LogInfo("Студент с ID 1 успешно обновлен"), Times.Once);
        }

        [Test]
        public void DeleteStudent_WithValidId_DeletesSuccessfully()
        {
            _mockStudentRepository.Setup(repo => repo.Exists(1)).Returns(true);

            _studentService.DeleteStudent(1);

            _mockStudentRepository.Verify(repo => repo.Delete(1), Times.Once);
            _mockLogger.Verify(log => log.LogInfo("Студент с ID 1 успешно удален"), Times.Once);
        }
    }
}
