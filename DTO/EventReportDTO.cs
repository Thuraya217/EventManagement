namespace EventManagement.DTO
{
    public class EventReportDTO
    {
        public int EventId { get; set; }
        public string Title { get; set; }
        public int MaxAttendees { get; set; } // Maximum number of attendees allowed
        public int CurrentAttendees { get; set; } // Current number of attendees
        public double FillPercentage { get; set; } // Percentage of event filled
        public List<AttendeeDTO> Attendees { get; set; } // List of attendees for the event
        public string? WeatherForecast { get; set; }  // Optional weather forecast for the event date
    }
}
