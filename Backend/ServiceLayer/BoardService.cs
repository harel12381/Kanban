using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer.Board;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class BoardService
    {
        private BoardFacade boards;
        internal BoardService(BoardFacade boards)
        {
            this.boards = boards;
        }
        public string AddBoard(long userID, string name) 
        {
            
            return JsonSerializer.Serialize(new Response<BoardSL>());
        }
        public string GetBoard(long userID, long boardID)
        {

            return JsonSerializer.Serialize(new Response<BoardSL>());
        }
        public string DelBoard(long userID, long boardID) 
        {
            return JsonSerializer.Serialize(new Response<object>());
        }

        public string ListBoards(long userID)
        {

            return JsonSerializer.Serialize(new Response<LinkedList<BoardSL>>());
        }
        public string LimitCol(long userID, long boardID, int col, int limit) 
        {
            return JsonSerializer.Serialize(new Response<object>());
        }
        public string ListBoardCol(long userID, long boardID, int col) 
        {
            return JsonSerializer.Serialize(new Response<LinkedList<TaskSL>>());
        }


    }
}
