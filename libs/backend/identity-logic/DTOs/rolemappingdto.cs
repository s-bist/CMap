namespace Cmap.IdentityLogic.DTOs;

public class RoleResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ClientId { get; set; }
    }

public class CreateRoleRequestDto
    {
        public string Name { get; set; }
        public int ClientId { get; set; }
    }

    // Used for the Role-Competency Mapping screen
public class MapCompetencyToRoleRequestDto
    {
        public int RoleId { get; set; }
        public int CompetencyId { get; set; }
    }