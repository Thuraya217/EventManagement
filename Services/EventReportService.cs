using AutoMapper;
using EventManagement.DTO;
using EventManagement.Repositories;
using System.Net.Http;

namespace EventManagement.Services
{
    public class EventReportService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;

        public EventReportService(IEventRepository eventRepository, IMapper mapper, HttpClient httpClient)
        {
            _eventRepository = eventRepository;
            _mapper = mapper;
            _httpClient = httpClient;
        }

        // Generate event report
        public async Task<IEnumerable<EventReportDTO>> GetEventReportsAsync()
        {
            var events = await _eventRepository.GetAllEventsAsync();

            return events.Select(ev => new EventReportDTO
            {
                EventId = ev.EventId,
                Title = ev.Title,
                MaxAttendees = ev.MaxAttendees,
                CurrentAttendees = ev.Attendees.Count,
                FillPercentage = ev.MaxAttendees == 0 ? 0 : (ev.Attendees.Count * 100.0 / ev.MaxAttendees),
                Attendees = ev.Attendees.Select(a => new AttendeeDTO
                {
                    AttendeeId = a.AttendeeId,
                    FullName = a.FullName,
                    Email = a.Email,
                    Phone = a.Phone,
                    RegisteredAt = a.RegisteredAt,
                    EventId = a.EventId
                }).ToList()
            }).ToList();
        }
        public async Task<IEnumerable<UpcomingEventReportDTO>> GetUpcomingEventsAsync()
        {
            var now = DateTime.UtcNow;
            var future = now.AddDays(30);

            var events = await _eventRepository.GetAllEventsAsync();
            var upcoming = events.Where(e => e.Date >= now && e.Date <= future);

            var list = new List<UpcomingEventReportDTO>();

            foreach (var ev in upcoming)
            {
                var weather = await GetWeatherForLocationAsync(ev.Location);

                list.Add(new UpcomingEventReportDTO
                {
                    Title = ev.Title,
                    Date = ev.Date,
                    Location = ev.Location,
                    AttendeeCount = ev.Attendees?.Count ?? 0,
                    Temperature = weather?.temperature ?? 0,
                    WindSpeed = weather?.windspeed ?? 0
                });
            }

            return list;
        }

        private async Task<(double temperature, double windspeed)?> GetWeatherForLocationAsync(string location)
        {
            double lat = 23.6, lon = 58.5; 

            if (location.ToLower().Contains("salalah"))
            {
                lat = 17.0194; lon = 54.0897;
            }

            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";
            var response = await _httpClient.GetFromJsonAsync<WeatherResponse>(url);

            return (response?.CurrentWeather?.Temperature ?? 0, response?.CurrentWeather?.WindSpeed ?? 0);
        }

        private class WeatherResponse
        {
            public CurrentWeather? CurrentWeather { get; set; }
        }

        private class CurrentWeather
        {
            public double Temperature { get; set; }
            public double WindSpeed { get; set; }
        }
    }
}
