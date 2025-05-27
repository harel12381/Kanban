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

        private readonly UserController controller = new UserController();
        private bool isPersited = false;

        private long userId;
        private string email;
        private string password;

        /// <summary>
        /// UserID Property
        /// </summary>
        public long UserId { get => userId; private set => userId = value; }

        /// <summary>
        /// User Email Property
        /// </summary>
        public string Email { get => email; private set => email = value; }

        public string Password
        {
            get => password;
            set
            {
                if (isPersited)
                {
                    Log.Info($"User is persisted, updated password for userID {UserId} in DB.");
                    controller.UpdatePassword(UserId, value);
                }
                this.password = value;
            }
        }
    }
}
