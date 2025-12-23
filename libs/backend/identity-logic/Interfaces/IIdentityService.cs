namespace Cmap.IdentityLogic.Interfaces;
using Cmap.IdentityLogic.DTOs;

public interface IIdentityService
{
    // Creation
    Task<ClientResponseDto> CreateClientAsync(CreateClientRequestDto dto);
    Task<CompetencyResponseDto> CreateCompetencyAsync(CreateCompetencyRequestDto dto);
    Task<RoleResponseDto> CreateRoleAsync(CreateRoleRequestDto dto);
    Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto dto);

    // Mapping (The Business Requirement)
    Task<bool> MapCompetencyToRoleAsync(MapCompetencyToRoleRequestDto dto);
    Task<bool> MapUserToRoleAsync(MapUserToRoleRequestDto dto);
}