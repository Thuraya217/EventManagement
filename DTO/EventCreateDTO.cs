namespace EventManagement.DTO
{
    public class EventCreateDTO
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime Date { get; set; }
        public string Location { get; set; }
        public int MaxAttendees { get; set; } // New field to track current number of attendees
    }
}
