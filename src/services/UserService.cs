using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UserManagementApi.Data;
using UserManagementApi.Interfaces;
using UserManagementApi.Models;

namespace UserManagementApi.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _context.Users
                .Include(u => u.Profile)
                .ToListAsync();
        }

        public async Task<User> AddUser(User newUser)
        {
            await _context.Users.AddAsync(newUser);
            await _context.SaveChangesAsync();
            return newUser;
        }

        public async Task<User?> GetUserById(int id)
        {
            return await _context.Users
                .Include(u => u.Profile)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<User?> UpdateUser(int id, User updatedUser)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Address = updatedUser.Address;

            // handle profile update if provided
            if (updatedUser.Profile != null)
            {
                var existingProfile = await _context.Profiles.FirstOrDefaultAsync(p => p.UserId == id);
                if (existingProfile == null)
                {
                    updatedUser.Profile.UserId = id;
                    await _context.Profiles.AddAsync(updatedUser.Profile);
                }
                else
                {
                    existingProfile.Bio = updatedUser.Profile.Bio;
                    existingProfile.AvatarUrl = updatedUser.Profile.AvatarUrl;
                }
            }

            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

          
            var profile = await _context.Profiles.FirstOrDefaultAsync(p => p.UserId == id);
            if (profile != null)
                _context.Profiles.Remove(profile);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}