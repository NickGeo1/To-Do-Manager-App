using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using To_Do_Management_System.Entities;
using To_Do_Management_System.Repositories;

namespace To_Do_Management_System.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepository;
        private readonly TaskRepository _taskRepository;
        

        public AuthService(UserRepository userRepository, TaskRepository taskRepository)
        {
            this._userRepository = userRepository;
            this._taskRepository = taskRepository;
        }

        public (List<TaskItem> tasks, string message) Login(User user)
        {
            try
            {
                //if user exists retrieve data
                if (_userRepository.UserExists(user))
                {
                    return (_taskRepository.GetTasksByUsername(user.Username), "");
                }

                return (null, "Wrong credentials. Please try again");
            }
            catch (Exception ex)
            {
                return (null, ex.Message);
            }

        }

        public (bool success, string message) Register(string userName, string password1, string password2)
        {
            if (!password1.Equals(password2))
                return (false, "Password missmatch, please try again");
            
            try
            {

                if (_userRepository.AddUser(new User(userName, password1)))
                    return (true, "User registered successfully!");
                else
                    return (false, "This username already exists");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
