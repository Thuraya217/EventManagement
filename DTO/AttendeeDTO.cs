namespace EventManagement.DTO
{
    public class AttendeeDTO
    {
        public int AttendeeId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string? Phone { get; set; }
        public DateTime RegisteredAt { get; set; }
        public int EventId { get; set; }
    }
}
