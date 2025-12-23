namespace Cmap.DataAccess.Entities;

public class Role {
    public int Id { get; set; }
    public string Name { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; }
    
    public ICollection<CompetencyRole> CompetencyRoles { get; set; }
    public ICollection<RoleUser> RoleUsers { get; set; }
}