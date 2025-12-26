using Data_Access_Layer.Data;
using Data_Access_Layer.Interface;
using ModelLayer.DTOs.Login;
using ModelLayer.DTOs.Register;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Repository
{
    public class UserRepository : IUserRepository
    {
        public ApplicationDbContext context;

        public UserRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public User addUser(User user)
        {

            var exists = context.users.Any(u => u.Email.ToLower() == user.Email.ToLower());

            if (exists)
            {
                throw new Exception("Email alread register");
            }

            user.CreatedAt = DateTime.Now;
            user.ChangedAt = DateTime.Now;
           
            context.users.Add(user);
            context.SaveChanges();
            return user;
        }

        public User deleteUserByID(int id)
        {
            var deleteUser = context.users.FirstOrDefault(user => user.UserId == id);

            if (deleteUser != null)
            {
                context.users.Remove(deleteUser);
                return deleteUser;
            }
            else
            {
                throw new Exception("User Not Found");
            }
        }

        public User GetUserById(int id)
        {
            var getUser = context.users.FirstOrDefault(user => user.UserId == id);
            return getUser;
        }

        public List<User> GetUsers()
        {
            var users = context.users.ToList();

            return users;
        }

        public User updateUser(User user , int id)
        {
            var updateUser = context.users.FirstOrDefault(user => user.UserId == id);

            updateUser.LastName = user.LastName;
            updateUser.FirstName = user.FirstName;
            updateUser.Email = user.Email;
            updateUser.Password = user.Password;

            return updateUser;
        }

       
    }
}
