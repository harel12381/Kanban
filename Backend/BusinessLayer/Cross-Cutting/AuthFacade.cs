using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting
{
    internal class AuthFacade
    {
        private Dictionary<long, bool> userStatus;

        public AuthFacade()
        {
            userStatus = new Dictionary<long, bool>();
        }

        public bool IsLoggedIn(long userId)
        {
            return false;
        }

        public void Login(long userId)
        {
            return;
        }

        public void Logout(long userId)
        {
            return;
        }
    }
}
