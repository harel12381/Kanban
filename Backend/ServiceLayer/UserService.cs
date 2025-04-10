using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer.User;
namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class UserService
    {
        private UserFacade userFacade;
        internal UserService(UserFacade userFacade)
        {
            this.userFacade = userFacade;
        }
        public string Register(string email, string pass) 
        {

            return JsonSerializer.Serialize(new Response<UserSL>());
        }
        public string Login(string email, string pass)
        {
            //created for testing purposes
            UserSL a = new UserSL(new UserBL(1, email, pass));
            return JsonSerializer.Serialize(new Response<UserSL>(a));
           
        }
        public string Logout(long id) 
        {
            return JsonSerializer.Serialize(new Response<object>());
        }

    }
}
