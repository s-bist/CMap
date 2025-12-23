namespace Cmap.DataAccess.Entities;

public class Client {
    public int Id { get; set; }
    public string Name { get; set; }
    public string Industry { get; set; }
    
    // Navigation Properties
    public ICollection<Competency> Competencies { get; set; }
    public ICollection<Role> Roles { get; set; }
    public ICollection<User> Users { get; set; }
}