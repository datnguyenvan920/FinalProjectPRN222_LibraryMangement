using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryServerSide.Interfaces;
using LibraryServerSide.Models;
using SharedDTO.Server_ClientDTO;

namespace LibraryServerSide.Services
{
    public class UserServices : IUsers
    {
        public LibraryDbContext _context;

        public UserServices(LibraryDbContext context)
        {
            _context = context;
        }

        public Task AddUserAsync(UserDTO newUser)
        {
            User user = new User
            {
                Username = newUser.Username,
                Email = newUser.Email,
                FullName = newUser.FullName,
                Phone = newUser.Phone,
                Address = newUser.Address,
                Role = newUser.Role,
                PasswordHash = newUser.PasswordHash,
                CreatedDate = DateTime.UtcNow,
                IsActive = newUser.IsActive
            };
            _context.Users.Add(user);
            return _context.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int userId)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
        }

        public Task<List<UserDTO>> GetAllUsersAsync(int pageNumber, int pageSize)
        {
            if (pageNumber <= 0 || pageSize <= 0)
            {
                pageNumber = 1;
                pageSize = 1000;
            }
            return Task.FromResult(
                _context.Users
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .Select(user => new UserDTO
                    {
                        UserId = user.UserId,
                        Username = user.Username,
                        Email = user.Email,
                        FullName = user.FullName,
                        Phone = user.Phone,
                        Address = user.Address,
                        Role = user.Role,
                        PasswordHash = user.PasswordHash,
                        CreatedDate = user.CreatedDate,
                        IsActive = user.IsActive
                    })
                    .ToList()
            );
        }

        public Task<UserDTO?> GetUserByIdAsync(int userId)
        {
            return Task.FromResult(
                _context.Users
                    .Where(user => user.UserId == userId)
                    .Select(user => new UserDTO
                    {
                        UserId = user.UserId,
                        Username = user.Username,
                        Email = user.Email,
                        FullName = user.FullName,
                        Phone = user.Phone,
                        Address = user.Address,
                        Role = user.Role,
                        PasswordHash = user.PasswordHash,
                        CreatedDate = user.CreatedDate,
                        IsActive = user.IsActive
                    })
                    .FirstOrDefault()
            );
        }

        public async Task UpdateUserAsync(UserDTO updatedUser)
        {
            _context.Users.Update(new User
            {
                UserId = updatedUser.UserId,
                Username = updatedUser.Username,
                Email = updatedUser.Email,
                FullName = updatedUser.FullName,
                Phone = updatedUser.Phone,
                Address = updatedUser.Address,
                Role = updatedUser.Role,
                PasswordHash = updatedUser.PasswordHash,
                CreatedDate = updatedUser.CreatedDate,
                IsActive = updatedUser.IsActive
            });

            await _context.SaveChangesAsync();
        }

        public UserDTO Login(string username, string passwordHash)
        {
            var user = _context.Users
                .Where(u => u.Username == username && u.PasswordHash == passwordHash)
                .Select(user => new UserDTO
                {
                    UserId = user.UserId,
                    Username = user.Username,
                    Email = user.Email,
                    FullName = user.FullName,
                    Phone = user.Phone,
                    Address = user.Address,
                    Role = user.Role,
                    PasswordHash = user.PasswordHash,
                    CreatedDate = user.CreatedDate,
                    IsActive = user.IsActive
                })
                .FirstOrDefault();
            return user;
        }

        public UserDTO Register(UserDTO newUser)
        {
            User user = new User
            {
                Username = newUser.Username,
                Email = newUser.Email,
                FullName = newUser.FullName,
                Phone = null,
                Address = null,
                Role = "Member",
                PasswordHash = newUser.PasswordHash,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };
            _context.Users.Add(user);
            _context.SaveChanges();
            newUser.UserId = user.UserId;
            newUser.Role = user.Role;
            newUser.IsActive = user.IsActive;
            newUser.CreatedDate = user.CreatedDate;
            return newUser;
        }
    }
}
