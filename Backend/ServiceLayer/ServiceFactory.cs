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
    internal class ServiceFactory
    {
        private static AuthFacade authFacade = new AuthFacade();
        private static UserFacade userFacade = new UserFacade(authFacade);
        private static TaskFasade taskFacade = new TaskFasade(authFacade);
        private static BoardFacade BoardFacadee = new BoardFacade(authFacade);

        private TaskService taskService = new TaskService(taskFacade);
        private UserService userService = new UserService(userFacade);
        private BoardService boardService = new BoardService(BoardFacadee);
    }
}
