namespace Cmap.DataAccess.Entities;

public class CompetencyRole {
    public int CompetenciesId { get; set; } // Matches PK in your SQL
    public int RoleId { get; set; }         // Matches PK in your SQL
    
    // Optional shadow properties from your SQL script
    public int? CompetencyId { get; set; }
    public int? RoleId1 { get; set; }

    public Competency Competency { get; set; }
    public Role Role { get; set; }
}