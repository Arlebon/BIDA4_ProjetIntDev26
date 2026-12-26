using PIDJunior.API.DTOs.UserDTO;
using PIDJunior.DL.Entities;

namespace PIDJunior.API.Mappers
{
    public static class UserMapper
    {
        public static User ToUser(this UserRegisterFormDTO form)
        {
            return new User
            {
                Username = form.Username,
                Email = form.Email,
                Password = form.Password,
                IsAdmin = false,
            };
        }

        public static UserListAdminDTO ToUserListAdmin(this User user)
        {
            return new UserListAdminDTO
            {
                Id = user.Id,
                Username = user.Username,
                IsAdmin = user.IsAdmin,
            };
        }
    }
}
