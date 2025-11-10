namespace CodigoSeguro.Models.ViewModels
{
    public class UserSubmitViewModel
    {
        public string? Username { get; set; }
        public string? Email { get; set; }
    }

    public class UserResponseViewModel
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public UserDataViewModel? Data { get; set; }
        public Dictionary<string, string>? Errors { get; set; }
    }

    public class UserDataViewModel
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
