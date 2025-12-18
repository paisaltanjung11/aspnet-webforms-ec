using ProjectPSD.Handler;
using ProjectPSD.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProjectPSD.Controller
{
    public class UsersController
    {
        public static string insertUser(string UserName, string UserEmail, string Password, string confirmPassword, bool isMale, DateTime UserDOB, string UserRole)
        {
            if (UserName.Length <= 5 || UserName.Length >= 30 || !UserName.All(c => Char.IsLetter(c) || Char.IsWhiteSpace(c)))
            {
                return "User name length must be between 5 and 30 and alphabet with space only.";
            }
            else if (!UserEmail.Contains("@"))
            {
                return "Email must contain '@'";
            }
            else if (Password.Length <= 8 || !Password.All(c => Char.IsLetterOrDigit(c)))
            {
                return "Password must at least 8 character and Alphanumerical";
            }
            else if (Password != confirmPassword)
            {
                return "Password and confirm password must be same";
            }
            else
            {
                string gender;
                if (isMale)
                {
                    gender = "Male";
                }
                else
                {
                    gender = "Female";
                }
                
                return UsersHandler.insertUser(UserName, UserEmail, Password, gender, UserDOB, UserRole);
            }
        }

        public static string updateUsersProfile(int UserID, string UserName, string UserEmail, bool isMale)
        {
            if (UserName.Length <= 5 || UserName.Length >= 30 || !UserName.All(c => Char.IsLetter(c) || Char.IsWhiteSpace(c)))
            {
                return "User name length must be between 5 and 30 and alphabet with space only.";
            }
            else if (!UserEmail.Contains("@"))
            {
                return "Email must contain '@'";
            }
            else
            {
                string gender;
                if (isMale)
                {
                    gender = "Male";
                }
                else
                {
                    gender = "Female";
                }

                if (!UsersHandler.updateUsersProfile(UserID, UserName, UserEmail, gender))
                {
                    return "User has already exist";
                }
                else
                {
                    return "";
                }
            }
        }

        public static string updateUsersPassword(int UserID, string oldPassword, string newPassword, string confirmPassword)
        {
            if(newPassword.Length <= 8 || !newPassword.All(c => Char.IsLetterOrDigit(c)))
            {
                return "Password must at least 8 character and Alphanumerical";
            }
            else if(newPassword != confirmPassword)
            {
                return "Password and confirm password must be same";
            }
            else
            {
                return UsersHandler.updateUsersPassword(UserID, oldPassword, newPassword, confirmPassword);
            }
        }

        public static string validateUser(string UserName, string Password)
        {
            User user = getUserByName(UserName);

            if(user == null || user.UserPassword != Password)
            {
                return "User does not exist";
            }
            else
            {
                return "";
            }
        }

        public static User getUserByName(string UserName)
        {
            return UsersHandler.getUserByName(UserName);
        }
    }
}