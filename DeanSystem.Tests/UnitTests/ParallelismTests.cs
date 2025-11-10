using DeanSystem.Core.Models;
using DeanSystem.Core.Services;
using DeanSystem.Core.Logging;
using DeanSystem.Services.Implementations;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace DeanSystem.Tests.UnitTests
{
    [TestFixture]
    public class ParallelismTests
    {
        private Mock<ILoggerManager> _mockLogger;
        private Mock<IStudentService> _mockStudentService;
        private Mock<IGradeService> _mockGradeService;
        private ReportService _reportService;

        [SetUp]
        public void Setup()
        {
            _mockLogger = new Mock<ILoggerManager>();
            _mockStudentService = new Mock<IStudentService>();
            _mockGradeService = new Mock<IGradeService>();
            _reportService = new ReportService(_mockLogger.Object, _mockStudentService.Object, _mockGradeService.Object);
        }

        [Test]
        public void GenerateReportsForAllGroupsSequential_WithMultipleGroups_GeneratesAllReports()
        {
            var groups = new List<Group>
            {
                new Group { Id = 1, Name = "Group1" },
                new Group { Id = 2, Name = "Group2" },
                new Group { Id = 3, Name = "Group3" }
            };

            var result = _reportService.GenerateReportsForAllGroupsSequential(groups);

            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result.All(r => !string.IsNullOrEmpty(r.GroupName)), Is.True);
        }

        [Test]
        public void GenerateReportsForAllGroupsParallel_WithMultipleGroups_GeneratesAllReports()
        {
            var groups = new List<Group>
            {
                new Group { Id = 1, Name = "Group1" },
                new Group { Id = 2, Name = "Group2" },
                new Group { Id = 3, Name = "Group3" }
            };

            var result = _reportService.GenerateReportsForAllGroupsParallel(groups);

            Assert.That(result.Count, Is.EqualTo(3));
            Assert.That(result.All(r => !string.IsNullOrEmpty(r.GroupName)), Is.True);
        }

        [Test]
        public void GenerateReportsForAllGroupsParallel_WithManyGroups_ShouldBeFasterThanSequential()
        {
            var groups = new List<Group>();
            for (int i = 0; i < 10; i++)
            {
                groups.Add(new Group { Id = i, Name = $"Group{i}" });
            }

            var sequentialTime = MeasureTime(() => 
                _reportService.GenerateReportsForAllGroupsSequential(groups));
            
            var parallelTime = MeasureTime(() => 
                _reportService.GenerateReportsForAllGroupsParallel(groups));

            Assert.That(parallelTime, Is.LessThan(sequentialTime * 0.8), 
                "Параллельная версия должна быть быстрее последовательной");
        }

        [Test]
        public void GeneratePerformanceReport_ReturnsValidReport()
        {
            var result = _reportService.GeneratePerformanceReport(1);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.GroupName, Does.Contain("Группа"));
            Assert.That(result.ReportType, Is.EqualTo("Performance"));
        }

        private long MeasureTime(Action action)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            action();
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }
    }
}
