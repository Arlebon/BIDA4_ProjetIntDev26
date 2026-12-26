namespace PIDJunior.API.DTOs.UserDTO
{
    public class UserListAdminDTO
    {
        public int Id { get; set; }

        public string Username { get; set; } = null!;

        public bool IsAdmin { get; set; }
    }
}
