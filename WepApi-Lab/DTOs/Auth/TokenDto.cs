namespace WepApi_Lab.DTOs.Auth
{
    public record TokenDto
  (
      string AccessToken,
      int DurationInMinutes,
      string TokenType = "Bearer"
  );
}
