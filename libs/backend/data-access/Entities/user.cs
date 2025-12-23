namespace Cmap.DataAccess.Entities;

public class User {
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; }
    
    public ICollection<RoleUser> RoleUsers { get; set; }
}