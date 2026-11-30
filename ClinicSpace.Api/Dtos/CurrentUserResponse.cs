using ClinicSpace.Api.Models;

namespace ClinicSpace.Api.Dtos;

/// <summary>Never includes the password hash.</summary>
public record CurrentUserResponse(int Id, string FullName, string Email, string Role)
{
    public static CurrentUserResponse From(User user) =>
        new(user.Id, user.FullName, user.Email, user.Role.ToString());
}
