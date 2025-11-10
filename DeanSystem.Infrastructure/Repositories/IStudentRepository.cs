using DeanSystem.Core.Models;
using System.Collections.Generic;

namespace DeanSystem.Infrastructure.Repositories
{
    public interface IStudentRepository
    {
        Student GetById(int id);
        IEnumerable<Student> GetAll();
        void Add(Student student);
        void Update(Student student);
        void Delete(int id);
        IEnumerable<Student> GetByGroupId(int groupId);
        bool Exists(int id);
    }
}
