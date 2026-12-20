using System.ComponentModel.DataAnnotations;
namespace TaskFlow.Blazor.Models.Auth;
public sealed class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
