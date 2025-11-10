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
    public class GradeServiceTests
    {
        private Mock<IGradeRepository> _mockGradeRepository;
        private Mock<IStudentRepository> _mockStudentRepository;
        private Mock<ILoggerManager> _mockLogger;
        private GradeService _gradeService;

        [SetUp]
        public void Setup()
        {
            _mockGradeRepository = new Mock<IGradeRepository>();
            _mockStudentRepository = new Mock<IStudentRepository>();
            _mockLogger = new Mock<ILoggerManager>();
            _gradeService = new GradeService(_mockGradeRepository.Object, _mockStudentRepository.Object, _mockLogger.Object);
        }

        [Test]
        public void AddGrade_WithValidData_AddsGradeSuccessfully()
        {
            var grade = new Grade { StudentId = 1, DisciplineId = 1, Value = "5" };
            _mockStudentRepository.Setup(repo => repo.Exists(1)).Returns(true);

            _gradeService.AddGrade(grade);

            _mockGradeRepository.Verify(repo => repo.Add(grade), Times.Once);
        }

        [Test]
        public void CalculateAverageGrade_WithNoGrades_ReturnsZero()
        {
            _mockGradeRepository.Setup(repo => repo.GetByStudentId(1))
                .Returns(new List<Grade>());

            var result = _gradeService.CalculateAverageGrade(1);

            Assert.That(result, Is.EqualTo(0));
        }
    }
}
