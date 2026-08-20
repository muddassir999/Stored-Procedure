using WebApplication55.model;

namespace WebApplication55.dto
{
    public class AuthResponseDto
    {
        public User user { get; set; }

        public string AccessToken { get; set; }

        public string Refreshtoken { get; set;}

    }
}
