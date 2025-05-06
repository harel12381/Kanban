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
        private readonly UserFacade userFacade;
        internal UserService(UserFacade userFacade)
        {
            this.userFacade = userFacade;
        }
        public string Register(string email, string pass) 
        {
            UserSL newUser;
            try
            {
                newUser = new UserSL(userFacade.Register(email, pass));
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new Response<UserSL>(ex.Message));
            }
            return JsonSerializer.Serialize(new Response<UserSL>(newUser));
        }
        public string Login(string email, string pass)
        {
            UserSL user;
            try
            {
                user = new UserSL(userFacade.Login(email, pass));
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new Response<UserSL>(ex.Message));
            }
            return JsonSerializer.Serialize(new Response<UserSL>(user));
           
        }
        public string Logout(string email) 
        {
            try
            {
                userFacade.Logout(email);
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new Response<object>(ex.Message));
            }

            return JsonSerializer.Serialize(new Response<object>());
        }

        public string GetUserId(string email)
        {
            long id;
            try
            {
                id = userFacade.GetUserId(email);
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new Response<long>(ex.Message));
            }
            return JsonSerializer.Serialize (new Response<long> (id));
        }
    }
}
