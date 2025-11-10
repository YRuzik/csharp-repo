using System.Collections.Generic;

namespace DeanSystem.Core.Services
{
    public interface ICalculatorService
    {
        double CalculateAverageGrade(List<int> grades);
        bool IsEligibleForScholarship(List<int> grades);
    }
}
