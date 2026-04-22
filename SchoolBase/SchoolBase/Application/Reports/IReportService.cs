using SchoolBase.Application.Reports.Models;
using SchoolBase.Reports.DayOfWeekActivity;
using SchoolBase.Reports.GroupLeadersAndLaggards;
using SchoolBase.Reports.GroupTrend;
using SchoolBase.Reports.StudentMonthlyProgress;
using SchoolBase.Reports.StudentPassRate;
using SchoolBase.Reports.StudentPassRateSummary;
using SchoolBase.Reports.StudentRating;
using SchoolBase.Reports.StudentTestResults;

namespace SchoolBase.Application.Reports
{
    public interface IReportService
    {
        Task<IEnumerable<GroupLeadersAndLaggardsItem> GetGroupLeadersAndLaggardsAsync(GroupLeadersAndLaggardsFilter filter);
        Task<IEnumerable<StudentTestResultsItem> GetStudentTestResultsAsync(StudentTestResultsFilter filter);
        Task<IEnumerable<GroupTrendItem> GetGroupTrendAsync(GroupTrendFilter filter);
        Task<IEnumerable<StudentRatingItem> GetStudentRatingAsync(StudentRatingFilter filter);
        Task<IEnumerable<StudentMonthlyProgressItem> GetStudentMonthlyProgressAsync(StudentMonthlyProgressFilter filter);
        Task<IEnumerable<StudentPassRateItem> GetStudentPassRateAsync(StudentPassRateFilter filter);
        Task<StudentPassRateSummaryItem?> GetStudentPassRateSummaryAsync(StudentPassRateSummaryFilter filter);
        Task<IEnumerable<DayOfWeekActivityItem> GetDayOfWeekActivityAsync(DayOfWeekActivityFilter filter);
        Task<IEnumerable<DifficultQuestionItem»> GetDifficultQuestionsAsync(DifficultQuestionsFilter filter);
    }

}
