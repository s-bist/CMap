namespace Cmap.IdentityLogic.DTOs;

public class ClientResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Industry { get; set; }
    }

public class CreateClientRequestDto
    {
        public string Name { get; set; }
        public string Industry { get; set; }
    }