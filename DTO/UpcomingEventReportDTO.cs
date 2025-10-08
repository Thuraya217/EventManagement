namespace EventManagement.DTO
{
    public class UpcomingEventReportDTO
    {
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public int AttendeeCount { get; set; }
        public double Temperature { get; set; }
        public double WindSpeed { get; set; }
    }
}
