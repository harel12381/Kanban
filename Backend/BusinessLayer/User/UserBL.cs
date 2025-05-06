using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer.User
{
    internal class UserBL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly long id;
        private string password;
        private string email;

        public UserBL (long id, string email, string password)
        {
            if (!IsValidPassword(password))
            {
                Log.Error($"Critical error: Creation of user faild, password {password} is invalid.");
                throw new ArgumentException("not a valid password");
            }
            this.id = id;
            this.password = password;
            Email = email;
            Log.Info($"User with email {email} and id {id} created successfully.");
        }

        
        public long Id { get => id; }
        public string Email 
        { 
            get => email; 
            set 
            {
                if (!value.Contains('@') || !value.Contains('.') || value.Length < 3)
                {
                    Log.Error($"Critical error: Creation of user failed, email {value} is invalid.");
                    throw new ArgumentException("email must be of sort \"name@mail.postfix\"");
                }
                email = value;
            } 
        }
    

        public bool Login (string password)
        {
            return this.password.Equals(password);
        }

        private bool IsValidPassword(string password) 
        {
            if (password.Length < 6 || password.Length > 20)
                return false;

            bool upper = false, lower = false, digit = false;
            foreach (char c in password) 
            {
                if (char.IsUpper(c)) upper = true;
                if (char.IsLower(c)) lower = true;
                if (char.IsDigit(c)) digit = true;
                if (upper && lower && digit)
                    return true;
            }
            return false;
            
        }
        
        public bool ChangePassword (string newPassword)
        {
            if (newPassword.Equals(this.password))
            {
                Log.Error($"Critical error: Attempt to change password to the same value {newPassword}.");
                throw new ArgumentException("new password can't be the same as old one.");
            }
            if (IsValidPassword(newPassword))
            {
                Log.Info($"User {email} changed password successfully.");
                password = newPassword;
                return true;
            }
            Log.Error($"Critical error: Attempt to change password to an invalid value {newPassword}.");
            return false;
        }
    }
}
