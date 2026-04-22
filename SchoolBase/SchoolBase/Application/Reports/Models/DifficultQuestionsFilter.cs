namespace SchoolBase.Application.Reports.Models
{
    public class DifficultQuestionsFilter
    {
        public int? DirectionId { get; set; }
        public int? CourseId { get; set; }
        public int MinTotalAnswers { get; set; } = 5;
    }
}
