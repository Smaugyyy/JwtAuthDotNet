namespace JwtAuthDotNet.Dtos
{
    public class RefreshTokenRequestDto
    {
        public int UserId { get; set; }
        public required string RequestToken { get; set; }
    }
}
