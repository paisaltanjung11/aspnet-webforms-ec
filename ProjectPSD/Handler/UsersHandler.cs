using ProjectPSD.Model;
using ProjectPSD.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.ClientServices.Providers;

namespace ProjectPSD.Handler
{
    public class UsersHandler
    {
        public static string insertUser(string UserName, string UserEmail, string UserPassword, string UserGender, DateTime UserDOB, string UserRole)
        {
            if(getUserByName(UserName) == null)
            {
                UserRepository.insertUser(UserName, UserEmail, UserPassword, UserGender, UserDOB, UserRole);
                return "";
            }
            else
            {
                return "User has already exist";
            }
        }

        public static bool updateUsersProfile(int UserID, string UserName, string UserEmail, string UserGender)
        {
            if(getUserByName(UserName) == null || getUserByName(UserName).UserID == UserID)
            {
                User user = UserRepository.getUserByUserID(UserID);
                UserRepository.updateUser(UserID, UserName, UserEmail, user.UserPassword, UserGender, user.UserDOB, user.UserRole);
                return true;
            }
            else
            {
                return false;
            }
        }

        public static string updateUsersPassword(int UserID, string oldPassword, string newPassword, string confirmPassword)
        {
            User user = UserRepository.getUserByUserID(UserID);
            if(user.UserPassword != oldPassword)
            {
                return "Incorrect old password";
            }
            else
            {
                UserRepository.updateUser(UserID, user.UserName, user.UserEmail, confirmPassword, user.UserGender, user.UserDOB, user.UserRole);
                return "";
            }
        }

        public static List<User> getUsers()
        {
            return UserRepository.getUsers();
        }

        public static User getUserByName(string UserName)
        {
            return UserRepository.getUserbyName(UserName);
        }
    }
}