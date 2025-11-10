using DeanSystem.Core.Models;
using System.Collections.Generic;

namespace DeanSystem.Core.Services
{
    public interface IGradeService
    {
        void AddGrade(Grade grade);
        void UpdateGrade(Grade grade);
        IEnumerable<Grade> GetGradesForStudent(int studentId);
        IEnumerable<Grade> GetGradesForDiscipline(int disciplineId);
        double CalculateAverageGrade(int studentId);
    }
}
