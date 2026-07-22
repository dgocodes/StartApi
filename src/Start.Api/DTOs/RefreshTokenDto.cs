using System.ComponentModel.DataAnnotations;

namespace Start.Api.DTOs;

public record RefreshTokenRequest(
    [Required] string RefreshToken
);