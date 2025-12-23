namespace Cmap.IdentityLogic.DTOs;

public class CompetencyResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int ClientId { get; set; }
    }

public class CreateCompetencyRequestDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int ClientId { get; set; }
    }