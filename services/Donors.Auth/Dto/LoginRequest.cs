using System.ComponentModel.DataAnnotations;

namespace Donors.Auth.Dto;

public sealed record LoginRequest(
    [Required(AllowEmptyStrings = true)] string Login,
    [Required(AllowEmptyStrings = true)] string Password);
