using ProjectPSD.Factory;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Repository
{
    public class UserRepository
    {
        private static LOrdCardShopEntities1 db = new LOrdCardShopEntities1();

        public static User getUserbyName(string UserName)
        {
            return db.Users.FirstOrDefault(u => u.UserName == UserName);
        }

        public static User getUserByUserID(int UserID)
        {
            return db.Users.Find(UserID);
        }

        public static void insertUser(string UserName, string UserEmail, string UserPassword, string UserGender, DateTime UserDOB, string UserRole)
        {
            User user = UsersFactory.createUsers(UserName, UserEmail, UserPassword, UserGender, UserDOB, UserRole);
            db.Users.Add(user);
            db.SaveChanges();
        }

        public static void updateUser(int UserID, string UserName, string UserEmail, string UserPassword, string UserGender, DateTime UserDOB, string UserRole)
        {
            User user = getUserByUserID(UserID);

            user.UserName = UserName;
            user.UserEmail = UserEmail;
            user.UserPassword = UserPassword;
            user.UserGender = UserGender;
            user.UserDOB = UserDOB;
            user.UserRole = UserRole;

            db.SaveChanges();
        }

        public static List<User> getUsers()
        {
            return db.Users.ToList();
        }

    }
}