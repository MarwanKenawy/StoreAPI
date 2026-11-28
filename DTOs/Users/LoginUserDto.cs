using System.ComponentModel.DataAnnotations;

namespace StoreAPI.DTOs.Users;

public class LoginUserDto
{
    [Required]
    [EmailAddress]
    [StringLength(254)]
    public string Email {get; set;} = string.Empty;

    [Required]
    public string Password {get; set;} = string.Empty;
}