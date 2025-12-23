namespace Cmap.DataAccess.Entities;

public class RoleUser {
    public int RolesId { get; set; }
    public int UserId { get; set; }
    
    public int? RoleId { get; set; }
    public int? UserId1 { get; set; }

    public Role Role { get; set; }
    public User User { get; set; }
}