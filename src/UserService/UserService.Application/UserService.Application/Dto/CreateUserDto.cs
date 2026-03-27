using System.ComponentModel.DataAnnotations;

namespace UserService.Application.Dto;

public class CreateUserDto
{
    [Required]
    [Length(5, 10)]
    public string FirstName { get; set; }

    [Required]
    [Length(5, 10)]
    public string LastName { get; set; }

    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string Password { get; set; }
}