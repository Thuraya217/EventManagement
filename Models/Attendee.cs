
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventManagement.Models
{
    public class Attendee
    {
        [Key]
        public int AttendeeId { get; set; }
        [Required]
        [StringLength(80)]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public string? Phone { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.Now; // Default to current date and time
        // Foreign key
        [ForeignKey("Event")]
        public int EventId { get; set; }
        // Navigation property
        public Event Event { get; set; }

    }
}
