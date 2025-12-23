namespace Cmap.IdentityLogic.DTOs
{
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public int ClientId { get; set; }
    }

    public class CreateUserRequestDto
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public int ClientId { get; set; }
    }

    // Used for the User-Role Mapping screen
    public class MapUserToRoleRequestDto
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}