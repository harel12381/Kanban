using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.DataAccessLayer;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer.User
{
    /// <summary>
    /// Facade responsible for user‑related operations such as registration, log‑in/out and ID lookup.
    /// It maintains an in‑memory map of <see cref="UserBL"/> objects and coordinates authentication
    /// state with the shared <see cref="AuthFacade"/>.
    /// </summary>
    internal class UserFacade
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private long nextID;
        private Dictionary<string, UserBL> users;
        private AuthFacade authFacade;
        private readonly UserController controller = new UserController();


        /// <summary>
        /// Initializes a new instance of the <see cref="UserFacade"/> class.
        /// </summary>
        /// <param name="authFacade">Authentication façade used to record log‑in state across the system.</param>
        public UserFacade(AuthFacade authFacade)
        {
            nextID = 0;
            this.authFacade = authFacade;
            users = new Dictionary<string, UserBL>();
            Log.Info("UserFacade initialized.");
        }

        /// <summary>
        /// Attempts to log an existing user into the system.
        /// </summary>
        /// <param name="email">User's e‑mail address.</param>
        /// <param name="password">Password to verify.</param>
        /// <returns>The corresponding <see cref="UserBL"/> on successful authentication.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the user does not exist or is already logged‑in.</exception>
        /// <exception cref="ArgumentException">Thrown when the password is incorrect.</exception>
        public UserBL Login(string email, string password)
        {
            email = email.ToLowerInvariant();
            Log.Info($"Attempting to log in user with email: {email}");
            if (!users.ContainsKey(email))
            {
                Log.Error($"Critical error: Login failed: User with email {email} does not exist.");
                throw new InvalidOperationException("User does not exist");
            }

            bool loggedIn = false;
            try
            {
                loggedIn = authFacade.IsLoggedIn(users[email].Id);
            }
            catch (Exception ex)
            {
                Log.Error($"Critical error: Login failed for email {email}: {ex.Message}");
                throw new ArgumentException("email or password is incorrect");
            }

            if (loggedIn)
            {
                Log.Error($"Critical error: Login failed: User with email {email} is already logged in.");
                throw new InvalidOperationException("user already logged in");
            }

            if (users[email].Login(password))
            {
                authFacade.Login(users[email].Id);
                Log.Info($"User with email {email} successfully logged in.");
                return users[email];
            }
            else
            {
                Log.Error($"Critical error: Login failed: Incorrect email or password for email {email}.");
                throw new ArgumentException("email or password is incorrect");
            }
        }

        /// <summary>
        /// Registers a new user and automatically logs them in.
        /// </summary>
        /// <param name="email">Desired e‑mail address (must be unique).</param>
        /// <param name="password">Desired password.</param>
        /// <returns>The newly created <see cref="UserBL"/> instance.</returns>
        /// <exception cref="InvalidOperationException">Thrown if a user with the same e‑mail already exists.</exception>
        /// <exception cref="ArgumentException">Propagated from <see cref="UserBL"/> when credentials are invalid.</exception>
        public UserBL Register(string email, string password)
        {
            email = email.ToLowerInvariant();
            Log.Info($"Attempting to register user with email: {email}");
            if (users.ContainsKey(email))
            {
                Log.Error($"Critical error: Registration failed: User with email {email} already exists.");
                throw new InvalidOperationException("user already exist");
            }

            UserBL newUser = new UserBL(nextID, email, password);
            users[newUser.Email] = newUser;
            authFacade.Login(newUser.Id);
            nextID++;
            Log.Info($"User with email {email} successfully registered with ID {newUser.Id}.");
            return newUser;
        }

        /// <summary>
        /// Logs an existing user out of the system.
        /// </summary>
        /// <param name="email">E‑mail address of the user to log out.</param>
        /// <exception cref="InvalidOperationException">Thrown when the user does not exist.</exception>
        public void Logout(string email)
        {
            email = email.ToLowerInvariant();
            Log.Info($"Attempting to log out user with email: {email}");
            if (!users.ContainsKey(email))
            {
                Log.Error($"Critical error: Logout failed: User with email {email} does not exist.");
                throw new InvalidOperationException("user does not exist");
            }

            authFacade.Logout(users[email].Id);
            Log.Info($"User with email {email} successfully logged out.");
        }

        /// <summary>
        /// Retrieves the unique ID associated with the specified e‑mail.
        /// </summary>
        /// <param name="email">The user's e‑mail address.</param>
        /// <returns>The numeric user ID.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the user does not exist.</exception>
        public long GetUserId(string email)
        {
            email = email.ToLowerInvariant();
            if (!users.ContainsKey(email))
            {
                Log.Error($"Critical error: User ID retrieval failed: User with email {email} does not exist.");
                throw new InvalidOperationException("User does not exist");
            }
            if (authFacade.IsLoggedIn(users[email].Id))
            {
                Log.Info($"User ID retrived for email {email} with ID {users[email].Id}.");
                return users[email].Id;
            }
            else
            {
                Log.Error($"Critical error: User ID retrieval failed: User with email {email} is not logged in.");
                throw new InvalidOperationException("User is not logged in");
            }
        }

        /// <summary>
        /// Retrieves the unique email associated with the specified id.
        /// </summary>
        /// <param name="id">The user's id.</param>
        /// <returns>The user email.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the user does not exist.</exception>
        public string GetUserEmail(long id)
        {
            foreach (var user in users.Values)
            {
                if (user.Id == id)
                    return user.Email;
            }

                Log.Error($"Critical error: User email retrieval failed: User with id {id} does not exist.");
                throw new InvalidOperationException("User does not exist");
        }

        /// <summary>
        /// Loads all users from the database into the in‑memory user registry.
        /// </summary>
        public void LoadAllUser()
        {
            Log.Info("Loading all users from the database.");
            List<UserDAL> userDALs = controller.SelectAll();
            foreach (UserDAL userDAL in userDALs)
            {
                UserBL userBL = new UserBL(userDAL);
                users[userBL.Email] = userBL;
                authFacade.AddUser(userBL.Id);
                if (userBL.Id >= nextID)
                    nextID = userBL.Id + 1;
            }
            Log.Info($"Loaded {users.Count} users from the database.");
        }

        /// <summary>
        /// Deletes all user data from the in‑memory registry and clears the authentication state.
        /// </summary>
        public void DeleteData()
        {
            Log.Info("Deleting all user data from the in-memory registry.");
            users.Clear();
            nextID = 0;
            authFacade.DeleteData();
            controller.DeleteAllData(); // Clear the database aswell
            Log.Info("All user data deleted successfully.");
        }
    }
}
