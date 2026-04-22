namespace SchoolBase.Application.Reports.Models
{
    public class DifficultQuestionItem
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string TestTitle { get; set; } = string.Empty;
        public int TotalAnswers { get; set; }
        public int CorrectAnswers { get; set; }
        public decimal ErrorRate { get; set; }
        public int Rank { get; set; }
    }
}
