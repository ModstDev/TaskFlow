using System.ComponentModel.DataAnnotations;
namespace TaskFlow.Blazor.Models.Auth;
public sealed class RegisterRequest
{
    [Required, MinLength(3), MaxLength(50)] public string Username { get; set; } = "";
    [Required, EmailAddress, MaxLength(255)] public string Email { get; set; } = "";
    [Required, MinLength(8), MaxLength(100)] public string Password { get; set; } = "";
}
