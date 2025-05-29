using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.DataAccessLayer;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer.User
{
    /// <summary>
    /// Business‑layer representation of a system user.<br/>
    /// Validates credentials, handles authentication state via <see cref="Login"/>, and supports
    /// user‑initiated password changes.
    /// </summary>
    internal class UserBL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private readonly long id;
        private string password;
        private string email;
        private UserDAL dto;


        public const int MIN_PASSWORD_LENGTH = 6;
        public const int MAX_PASSWORD_LENGTH = 20;
        public const int MIN_EMAIL_LENGTH = 3;
        public const int MAX_EMAIL_LENGTH = 254;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserBL"/> class.
        /// </summary>
        /// <param name="id">Unique numeric identifier assigned by the system.</param>
        /// <param name="email">User's e‑mail address (must contain an <c>@</c> and a dot).</param>
        /// <param name="password">Initial password that must satisfy length and complexity rules.</param>
        /// <exception cref="ArgumentException">
        /// Thrown when <paramref name="password"/> fails complexity requirements or <paramref name="email"/> is invalid.
        /// </exception>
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
            if (dto != null)
                dto.Password = password;
            dto = new UserDAL(Id, Email, Password);
            dto.Save();
            Log.Info($"User with email {email} and id {id} created successfully.");
        }


        ///<summary>
        /// Initializes a new instance of the <see cref="UserBL"/> class from a data access layer user object.
        /// Does not persist or save the user again.
        /// </summary>
        /// <param name="dto">The <see cref="UserDAL"/> data transfer object to wrap.</param>
        public UserBL(UserDAL dto)
        {

            this.dto = dto;
            this.id = dto.Id;
            Email = dto.Email;
            password = dto.Password;
            Log.Info($"User with email {email} and id {id} loaded from database.");
        }

        /// <summary>
        /// Gets the immutable user identifier.
        /// </summary>
        public long Id { get => id; }

        /// <summary>
        /// Gets or sets the user's e‑mail address.
        /// </summary>
        /// <exception cref="ArgumentException">Thrown when the supplied address is not in a valid format.</exception>
        public string Email
        {
            get => email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 3 || value.Length > 254)
                {
                    Log.Error($"Critical error: Creation of user failed, email {value} is invalid (length).");
                    throw new ArgumentException("Invalid email length.", nameof(value));
                }

                if (value.Contains(' '))
                {
                    Log.Error($"Critical error: Creation of user failed, email {value} is invalid (whitespace).");
                    throw new ArgumentException("Email must not contain whitespace.", nameof(value));
                }

                int at = value.IndexOf('@');
                if (at <= 0 || at != value.LastIndexOf('@') || at == value.Length - 1)
                {
                    Log.Error($"Critical error: Creation of user failed, email {value} is invalid ('@' position).");
                    throw new ArgumentException("Email must contain a single '@' in the correct position.", nameof(value));
                }

                string domain = value.Substring(at + 1);
                int dot = domain.IndexOf('.');
                if (dot <= 0 || dot == domain.Length - 1)
                {
                    Log.Error($"Critical error: Creation of user failed, email {value} is invalid (domain part).");
                    throw new ArgumentException("Domain must contain a '.' in the correct position.", nameof(value));
                }

                email = value.ToLowerInvariant();
            }
        }

        /// <summary>
        /// Gets or sets the user's password.
        /// </summary>
        public string Password
        {
            get => password;
            //    private set
            //    {
            //        if (!IsValidPassword(value))
            //        {
            //            Log.Error($"Critical error: Attempt to set invalid password {value}.");
            //            throw new ArgumentException("not a valid password");
            //        }
            //        Log.Info($"User {email} changed password successfully.");
            //        password = value;
            //        if (dto != null)
            //            dto.Password = value; 
            //    }
            //}
        }

        /// <summary>
        /// Attempts to log the user in by validating the supplied password.
        /// </summary>
        /// <param name="password">Password to verify.</param>
        /// <returns><c>true</c> if the password matches; otherwise, <c>false</c>.</returns>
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

        /// <summary>
        /// Changes the user's password, enforcing the same complexity rules used at registration.
        /// </summary>
        /// <param name="newPassword">The new password value.</param>
        /// <returns><c>true</c> if the password was changed; <c>false</c> if it failed validation.</returns>
        /// <exception cref="ArgumentException">Thrown when the new password is identical to the current one.</exception>
        public bool ChangePassword(string newPassword)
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
