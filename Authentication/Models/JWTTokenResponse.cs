namespace Authentication.Models
{
    public class JWTTokenResponse
    {
        public int Id { get; set; }
        public string? Token { get; set; }
        public string EmailId { get; set; }
        public string Role { get; set; }
    }
}
