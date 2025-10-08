
using AutoMapper;
using EventManagement.DTO;
using EventManagement.Models;

namespace EventManagement.Mapping;

public class Mapping: Profile
{
    public Mapping()
    {

        CreateMap<Event, EventDTO>()
            .ForMember(dest => dest.CurrentAttendees, opt => opt.MapFrom(src => src.Attendees.Count));

        CreateMap<EventCreateDTO, Event>();
        CreateMap<Attendee, AttendeeDTO>();
        CreateMap<AttendeeDTO, Attendee>().ReverseMap();
    }
}


