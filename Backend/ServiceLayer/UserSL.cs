using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.User;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class UserSL
    {
        private readonly long id;
        private string email;
        
        internal UserSL(UserBL user) 
        {
            id = user.Id;
            email = user.Email;
        }
        public long Id { get; }
        public string Email { get; }
    }
}
