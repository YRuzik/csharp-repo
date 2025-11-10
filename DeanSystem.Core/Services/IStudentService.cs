using DeanSystem.Core.Models;
using System.Collections.Generic;

namespace DeanSystem.Core.Services
{
    public interface IStudentService
    {
        Student GetStudentById(int id);
        void AddStudent(Student student);
        void UpdateStudent(Student student);
        void DeleteStudent(int id);
        IEnumerable<Student> GetAllStudents();
        IEnumerable<Student> GetStudentsByGroup(int groupId);
    }
}
