namespace Cmap.DataAccess.Entities;

public class Competency {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; }
    
    public ICollection<CompetencyRole> CompetencyRoles { get; set; }
}