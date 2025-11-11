using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SharedDTO.Server_ClientDTO;

namespace LibraryServerSide.Interfaces
{
    public interface IUsers
    {
        Task<List<UserDTO>> GetAllUsersAsync(int pageNumber, int pageSize);
        Task<UserDTO> GetUserByIdAsync(int userId);
        Task AddUserAsync(UserDTO newUser);
        Task UpdateUserAsync(UserDTO updatedUser);
        Task DeleteUserAsync(int userId);
    }
}