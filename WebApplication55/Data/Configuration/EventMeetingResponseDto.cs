using WebApplication55.model;

namespace WebApplication55.Data.Configuration
{
    public class EventMeetingResponseDto
    {
        public bool Status { get; set; }

        public List<object> erros { get; set; }
        public List<EventMeetingDetails> ResponseData { get; set; }

    }
}
