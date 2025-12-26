using ModelLayer.DTOs.Register;
using ModelLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Access_Layer.Interface
{
    public interface IUserRepository
    {
        User addUser(User user);
        User updateUser(User user , int id);

        List<User> GetUsers();

        User GetUserById(int id);

        User deleteUserByID(int id);

    }
}
