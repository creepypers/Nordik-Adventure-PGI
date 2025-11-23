using System;
using System.Collections.Generic;
using System.Linq;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.Data;

namespace Nordik_Adventure_PGI.Services
{
    public static class UserService
    {
        public static List<User> GetAllUsers()
        {
            using var context = new NordikContext();
            return context.Users.ToList();
        }

        public static User? GetUserById(int userId)
        {
            using var context = new NordikContext();
            return context.Users.FirstOrDefault(u => u.UserId == userId);
        }

        public static User? GetUserByUsername(string username)
        {
            using var context = new NordikContext();
            return context.Users.FirstOrDefault(u => u.Username == username);
        }

        public static User? Authenticate(string username, string password)
        {
            using var context = new NordikContext();
            // In a real app, we would hash the password
            var user = context.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
            if (user != null)
            {
                user.LastLoginDate = DateTime.Now;
                context.SaveChanges();
            }
            return user;
        }

        public static void AddUser(User user)
        {
            using var context = new NordikContext();
            user.UserId = 0;
            user.CreatedDate = DateTime.Now;
            context.Users.Add(user);
            context.SaveChanges();
        }

        public static void UpdateUser(User user)
        {
            using var context = new NordikContext();
            var existing = context.Users.FirstOrDefault(u => u.UserId == user.UserId);
            if (existing != null)
            {
                existing.Username = user.Username;
                existing.Password = user.Password;
                existing.FullName = user.FullName;
                existing.Email = user.Email;
                existing.Role = user.Role;
                existing.IsActive = user.IsActive;
                existing.Department = user.Department;
                
                context.SaveChanges();
            }
        }

        public static void DeleteUser(int userId)
        {
            using var context = new NordikContext();
            var user = context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user != null)
            {
                context.Users.Remove(user);
                context.SaveChanges();
            }
        }
    }
}
