namespace Cmap.IdentityLogic.Services;

using Cmap.IdentityLogic.Interfaces;
using Cmap.IdentityLogic.DTOs;
using Cmap.DataAccess.Context; // Link to your DataAccess Library
using Cmap.DataAccess.Entities; 
using Microsoft.EntityFrameworkCore;

public class IdentityService : IIdentityService
{
    private readonly CmapDbContext _context;

    public IdentityService(CmapDbContext context)
    {
        _context = context;
    }

    public async Task<ClientResponseDto> CreateClientAsync(CreateClientRequestDto dto)
    {
        var client = new Client { Name = dto.Name, Industry = dto.Industry };
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return new ClientResponseDto { Id = client.Id, Name = client.Name, Industry = client.Industry };
    }

    public async Task<bool> MapCompetencyToRoleAsync(MapCompetencyToRoleRequestDto dto)
    {
        var mapping = new CompetencyRole
        {
            CompetenciesId = dto.CompetencyId,
            RoleId = dto.RoleId
        };

        _context.CompetencyRole.Add(mapping);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<UserResponseDto> CreateUserAsync(CreateUserRequestDto dto)
    {
        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            ClientId = dto.ClientId
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new UserResponseDto 
        { 
            Id = user.Id, 
            FullName = user.FullName, 
            Email = user.Email, 
            ClientId = user.ClientId 
        };
    }

    // --- Role Logic ---
    public async Task<RoleResponseDto> CreateRoleAsync(CreateRoleRequestDto dto)
    {
        var role = new Role
        {
            Name = dto.Name,
            ClientId = dto.ClientId
        };

        _context.Roles.Add(role);
        await _context.SaveChangesAsync();

        return new RoleResponseDto 
        { 
            Id = role.Id, 
            Name = role.Name, 
            ClientId = role.ClientId 
        };
    }

    // --- Mapping Logic (Join Tables) ---
    public async Task<bool> MapUserToRoleAsync(MapUserToRoleRequestDto dto)
    {
        var mapping = new RoleUser
        {
            RolesId = dto.RoleId,
            UserId = dto.UserId
        };

        _context.RoleUser.Add(mapping);
        var result = await _context.SaveChangesAsync();
        
        // Returns true if at least one row was affected in the DB
        return result > 0;
    }

    public async Task<CompetencyResponseDto> CreateCompetencyAsync(CreateCompetencyRequestDto dto)
    {
        var competency = new Competency
        {
            Name = dto.Name,
            Description = dto.Description,
            ClientId = dto.ClientId
        };

        _context.Competencies.Add(competency);
        await _context.SaveChangesAsync();

        return new CompetencyResponseDto 
        { 
            Id = competency.Id, 
            Name = competency.Name, 
            Description = competency.Description,
            ClientId = competency.ClientId
        };
    }
}