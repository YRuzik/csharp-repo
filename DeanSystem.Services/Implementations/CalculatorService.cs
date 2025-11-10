using DeanSystem.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DeanSystem.Services.Implementations
{
    public class CalculatorService : ICalculatorService
    {
        public double CalculateAverageGrade(List<int> grades)
        {
            if (grades == null || !grades.Any())
                return 0;

            if (grades.Any(g => g < 2 || g > 5))
                throw new ArgumentException("All grades must be between 2 and 5.");

            return grades.Average();
        }

        public bool IsEligibleForScholarship(List<int> grades)
        {
            var average = CalculateAverageGrade(grades);
            return average >= 4.5;
        }
    }
}
