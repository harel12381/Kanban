using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class UserDAL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        public const string UserIDColumnName = "ID";
        public const string UserEmailColumnName = "Email";
        public const string UserPasswordColumnName = "Password";

        private readonly UserController controller = new UserController();
        public bool IsPersisted { get; set; } = false;

        private long id;
        private string email;
        private string password;

        /// <summary>
        /// UserID Property
        /// </summary>
        public long Id { get => id; private set => id = value; }

        /// <summary>
        /// User Email Property
        /// </summary>
        public string Email { get => email; private set => email = value; }

        /// <summary>
        /// User Password Property, which updates the database if the user is already persisted.
        /// </summary>
        public string Password
        {
            get => password;
            set
            {
                if (IsPersisted)
                {
                    Log.Info($"User is persisted, updated password for userID {Id} in DB.");
                    controller.UpdatePassword(Id, value);
                }
                this.password = value;
            }
        }

        /// <summary>
        /// Constructor for UserDAL
        /// </summary>
        /// <param name="userID">The user Id.</param>
        /// <param name="email">The user email.</param>
        /// <param name="password">The user password.</param>
        public UserDAL(long userID, string email, string password)
        {
            Log.Info("Creating a new UserDAL instance.");
            this.Id = userID;
            this.Email = email;
            this.Password = password;
        }

        /// <summary>
        /// Saves the user to the database if not already persisted.
        /// </summary>
        public void Save()
        {
            if (!IsPersisted)
            {
                Log.Info($"Saving user with ID {Id} to the database.");
                if (controller.Insert(this))
                {
                    Log.Info($"User with ID {Id} saved successfully.");
                    IsPersisted = true;
                }
                else 
                { 
                    Log.Warn($"Failed to save user with ID {Id}.");
                    throw new InvalidOperationException("Failed to save user to the database");
                }
            }
            else
            {
                Log.Warn($"Error: User with ID {Id} is already persisted, no action taken.");
                throw new InvalidOperationException("User is already persisted");
            }
        }
    }
}
