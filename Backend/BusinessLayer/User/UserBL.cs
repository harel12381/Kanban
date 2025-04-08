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
        // Fields
        private readonly long _id;
        private string _password;
        private string _email;

        // Constractor
        public UserBL (long id, string password, string email)
        {
            _id = id;
            _password = password;
            _email = email;
        }

        // Properties
        public long Id { get; } // Id property.
        public string Email { get; set; } // Email property

         
        // Methods
        public bool login (string password)
        {
            return _password == password;
        }
        public bool changePassword (string newPassword)
        {
            if ( newPassword.Equals(_password))
            {
                return false;
            }
            if ( newPassword.Length < 6 ||  newPassword.Length > 20)
                return false;

            bool hasUpper = false;
            bool hasLower = false;
            bool hasDigit = false;

            foreach (char c in newPassword)
            {
                if( char.IsDigit(c)) hasDigit = true;
                else if( char.IsLower(c)) hasLower = true;
                else if ( char.IsUpper(c)) hasUpper = true;

                if ( hasDigit && hasLower && hasUpper )
                {
                    _password = newPassword;
                    return true;
                } 
            }
            return false;
        }
    }
}
