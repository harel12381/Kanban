using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Frontend.Model;
using IntroSE.Kanban.Backend.ServiceLayer;
using System.Text.Json;

namespace Frontend.Controllers
{
    internal class TaskController
    {
        private BoardService boardService;

        public TaskController(BoardService boardService)
        {
            this.boardService = boardService;
        }

        public ObservableCollection<TaskModel> GetTasks( long userId, long boardId, int columnId)
        {
            string jsonResponse = boardService.ListBoardCol(userId, boardId, columnId);
            Response<Dictionary<long, TaskSL>> response = JsonSerializer.Deserialize<Response<Dictionary<long, TaskSL>>>(jsonResponse);
            if (response.ErrorMessage != null)
            {
                throw new Exception(response.ErrorMessage);
            }
            var tasks = new List<TaskModel>();
            if (response.ReturnValue != null)
            {
                foreach (var task in response.ReturnValue.Values)
                {
                    tasks.Add(new TaskModel(task));
                }
            }
            return new ObservableCollection<TaskModel>(tasks);
        }
    }
}
