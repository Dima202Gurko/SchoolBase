using SchoolBase.Application.Reports.Models;
using SchoolBase.Infrastructure.Reports;
using SchoolBase.Reports.DayOfWeekActivity;
using SchoolBase.Reports.GroupLeadersAndLaggards;
using SchoolBase.Reports.GroupTrend;
using SchoolBase.Reports.StudentMonthlyProgress;
using SchoolBase.Reports.StudentPassRate;
using SchoolBase.Reports.StudentPassRateSummary;
using SchoolBase.Reports.StudentRating;
using SchoolBase.Reports.StudentTestResults;
using System.Data;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace SchoolBase.Application.Reports
{
    public class ReportService : IReportService
    {
        private readonly IDapperExecutor _dapper;
        public ReportService(IDapperExecutor dapper) => _dapper = dapper;

        public async Task<IEnumerable<GroupLeadersAndLaggardsItem> GetGroupLeadersAndLaggardsAsync(GroupLeadersAndLaggardsFilter filter)
            => await _dapper.QueryAsync<GroupLeadersAndLaggardsItem>(ReportQueries.GroupLeadersAndLaggards, filter);

        public async Task<IEnumerable<StudentTestResultsItem> GetStudentTestResultsAsync(StudentTestResultsFilter filter)
            => await _dapper.QueryAsync<StudentTestResultsItem>(ReportQueries.StudentTestResults, filter);

        public async Task<IEnumerable<GroupTrendItem> GetGroupTrendAsync(GroupTrendFilter filter)
            => await _dapper.QueryAsync<GroupTrendItem>(ReportQueries.GroupTrend, new
            {
                ds = filter.GroupIds?.ToArray(),
                            filter.DateFrom,
                            filter.DateTo
            });

        public async Task<IEnumerable<StudentRatingItem> GetStudentRatingAsync(StudentRatingFilter filter)
            => await _dapper.QueryAsync<StudentRatingItem>(ReportQueries.StudentRating, filter);

        public async Task<IEnumerable<StudentMonthlyProgressItem> GetStudentMonthlyProgressAsync(StudentMonthlyProgressFilter filter)
            => await _dapper.QueryAsync<StudentMonthlyProgressItem>(ReportQueries.StudentMonthlyProgress, filter);

        public async Task<IEnumerable<StudentPassRateItem> GetStudentPassRateAsync(StudentPassRateFilter filter)
            => await _dapper.QueryAsync<StudentPassRateItem>(ReportQueries.StudentPassRate, filter);

        public async Task<StudentPassRateSummaryItem?> GetStudentPassRateSummaryAsync(StudentPassRateSummaryFilter filter)
            => await _dapper.QueryFirstOrDefaultAsync<StudentPassRateSummaryItem>(ReportQueries.StudentPassRateSummary, filter);

        public async Task<IEnumerable<DayOfWeekActivityItem> GetDayOfWeekActivityAsync(DayOfWeekActivityFilter filter)
            => await _dapper.QueryAsync<DayOfWeekActivityItem>(ReportQueries.DayOfWeekActivity, filter);
        public async Task<IEnumerable<DifficultQuestionItem> GetDifficultQuestionsAsync(DifficultQuestionsFilter filter)
        {
            return await _dapper.QueryAsync<DifficultQuestionItem>(ReportQueries.DifficultQuestions, filter);
        }
    }
}
