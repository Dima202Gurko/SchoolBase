namespace SchoolBase.Application.Reports.Models
{
    public class StudentMonthlyProgressItem
    {
        public DateTime Month { get; set; }
        public string MonthLabel { get; set; } = string.Empty;
        public int Score { get; set; }
        public int CumulativeScore { get; set; }
    }
}
