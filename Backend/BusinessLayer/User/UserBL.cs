using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer.User
{
    internal class UserBL
    {
        private readonly long id;
        private string password;
        private string email;

        public UserBL (long id, string email, string password)
        {
            if (!IsValidPassword(password))
                throw new ArgumentException("not a valid password");
            this.id = id;
            this.password = password;
            Email = email;
        }

        
        public long Id { get => id; }
        public string Email 
        { 
            get => email; 
            set 
            {
                if (!value.Contains('@') || !value.Contains('.') || value.Length < 3)
                        throw new ArgumentException("email must be of sort \"name@mail.postfix\"");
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
            if ( newPassword.Equals(this.password))
                throw new ArgumentException("new password can't be the same as old one.");

            if (IsValidPassword(newPassword))
            {
                password = newPassword;
                return true;
            }

            return false;
        }
    }
}
