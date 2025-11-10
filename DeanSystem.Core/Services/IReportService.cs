using DeanSystem.Core.Models;
using System.Collections.Generic;

namespace DeanSystem.Core.Services
{
    public interface IReportService
    {
        List<Report> GenerateReportsForAllGroupsSequential(List<Group> groups);
        List<Report> GenerateReportsForAllGroupsParallel(List<Group> groups);
        List<Report> GenerateReportsForAllGroupsParallelTasks(List<Group> groups);
        Report GeneratePerformanceReport(int groupId);
        Report GenerateStatisticsReport(int groupId);
        Report GenerateAttendanceReport(int groupId);
    }
}
