namespace SchoolBase.Application.Reports.Models
{
    public class GroupTrendFilter
    {
        public List<int>? GroupIds { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
    }
}
