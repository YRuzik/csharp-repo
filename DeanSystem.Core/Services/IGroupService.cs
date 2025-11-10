using DeanSystem.Core.Models;
using System.Collections.Generic;

namespace DeanSystem.Core.Services
{
    public interface IGroupService
    {
        void AddGroup(Group group);
        Group GetGroupById(int id);
        IEnumerable<Group> GetAllGroups();
    }
}
