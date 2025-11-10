using DeanSystem.Core.Services;
using DeanSystem.Services.Implementations;
using NUnit.Framework;
using System;
using System.Collections.Generic;

namespace DeanSystem.Tests.UnitTests
{
    [TestFixture]
    public class CalculatorServiceTests
    {
        private CalculatorService _calculatorService;

        [SetUp]
        public void Setup()
        {
            _calculatorService = new CalculatorService();
        }

        [Test]
        public void CalculateAverageGrade_WithValidGrades_ReturnsCorrectAverage()
        {

            var grades = new List<int> { 5, 4, 3, 5 };

            var result = _calculatorService.CalculateAverageGrade(grades);

            Assert.That(result, Is.EqualTo(4.25));

        }


        [Test]
        public void CalculateAverageGrade_WithEmptyList_ReturnsZero()
        {
            var grades = new List<int>();

            var result = _calculatorService.CalculateAverageGrade(grades);

            Assert.That(result, Is.EqualTo(0));

        }


        [Test]
        public void CalculateAverageGrade_WithNull_ReturnsZero()
        {
            List<int> grades = null;

            var result = _calculatorService.CalculateAverageGrade(grades);

            Assert.That(result, Is.EqualTo(0));

        }


        [Test]
        public void CalculateAverageGrade_WithInvalidGrade_ThrowsArgumentException()
        {
            var grades = new List<int> { 5, 6 }; 

            var ex = Assert.Throws<ArgumentException>(() => 
                _calculatorService.CalculateAverageGrade(grades));

            Assert.That(ex.Message, Does.Contain("must be between 2 and 5"));

        }


        [Test]
        public void IsEligibleForScholarship_WithHighAverage_ReturnsTrue()
        {
            var grades = new List<int> { 5, 5, 4, 5 };

            var result = _calculatorService.IsEligibleForScholarship(grades);

            Assert.That(result, Is.True);

        }

        [Test]
        public void CalculateAverageGrade_WithAllSameGrades_ReturnsThatGrade()
        {
            var grades = new List<int> { 4, 4, 4, 4 };

            var result = _calculatorService.CalculateAverageGrade(grades);

            Assert.That(result, Is.EqualTo(4.0));
        }

        [Test]
        public void CalculateAverageGrade_WithMinimumValidGrades_ReturnsCorrectAverage()
        {
            var grades = new List<int> { 2, 3, 2 }; 

            var result = _calculatorService.CalculateAverageGrade(grades);

            Assert.That(result, Is.EqualTo(7.0 / 3).Within(0.001));
        }

        [Test]
        public void IsEligibleForScholarship_WithBorderlineAverage_ReturnsCorrectValue()
        {
            var eligibleGrades = new List<int> { 5, 5, 4, 5 };
            var borderlineGrades = new List<int> { 5, 4, 4, 5 };
    
            Assert.That(_calculatorService.IsEligibleForScholarship(eligibleGrades), Is.True);
            Assert.That(_calculatorService.IsEligibleForScholarship(borderlineGrades), Is.True);
        }

        [Test]
        public void IsEligibleForScholarship_WithAverageBelowThreshold_ReturnsFalse()
        {
            var notEligibleGrades = new List<int> { 4, 4, 4, 5 }; // 4.25 < 4.5
    
            var result = _calculatorService.IsEligibleForScholarship(notEligibleGrades);
    
            Assert.That(result, Is.False);
        }
    }
}
