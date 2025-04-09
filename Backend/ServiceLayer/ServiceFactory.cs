using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.BusinessLayer.Task;
using IntroSE.Kanban.Backend.BusinessLayer.User;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class ServiceFactory
    {


        private AuthFacade authFacade;
        private UserFacade userFacade;
        private BoardFacade BoardFacadee;

        private TaskService taskService;
        private UserService userService;
        private BoardService boardService;
    }
}
