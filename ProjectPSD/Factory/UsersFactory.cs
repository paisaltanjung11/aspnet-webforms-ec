using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Factory
{
    public class UsersFactory
    {
        public static User createUsers(string UserName, string UserEmail, string UserPassword, string UserGender, DateTime UserDOB, string UserRole)
        {
            User user = new User();
            user.UserName = UserName;
            user.UserEmail = UserEmail;
            user.UserPassword = UserPassword;
            user.UserGender = UserGender;
            user.UserDOB = UserDOB;
            user.UserRole = UserRole;

            return user;
        }
    }
}