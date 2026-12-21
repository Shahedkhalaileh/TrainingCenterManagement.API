using System.Security.Claims;
using TrainingCenterManagement.API.DTOs.Auth;
using TrainingCenterManagement.API.Models.Identity;

namespace TrainingCenterManagement.API.Interfaces;

public interface ITokenService
{
    AuthResponseDto CreateToken(
        ApplicationUser user,
        IList<string> roles,
        IList<Claim> userClaims);
}