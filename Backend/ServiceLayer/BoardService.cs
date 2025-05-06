using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using IntroSE.Kanban.Backend.BusinessLayer.Board;
using log4net;
using System.Reflection;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class BoardService
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private BoardFacade boards;
        internal BoardService(BoardFacade boards)
        {
            this.boards = boards;
            Log.Info($"BoardService Initilized");
        }
        public string AddBoard(long userID, string name) 
        {
            BoardSL newBoard;
            try
            {
                newBoard = new BoardSL(boards.AddBoard(userID, name));
            }
            catch(Exception e)
            {
                Log.Error($"Critical error: Creation of board  with name {name} for user-ID {userID} failed, with error {e.Message}");
                return JsonSerializer.Serialize(new Response<BoardSL>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<BoardSL>(newBoard));
        }
        public string GetBoard(long userID, long boardID)
        {
            BoardSL ret;
            try
            {
                ret = new BoardSL(boards.GetBoard(userID, boardID));
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<BoardSL>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<BoardSL>(ret));
        }
        public string DelBoard(long userID, long boardID) 
        {
            try
            {
                boards.DelBoard(userID, boardID);
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<object>());
        }

        public string ListBoards(long userID)
        {
            Dictionary<long, BoardSL> userBoards = new Dictionary<long, BoardSL>();
            try
            {
                foreach (BoardBL bl in boards.ListBoards(userID).Values)
                {
                    userBoards[bl.Id] = new BoardSL(bl);
                }
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<Dictionary<long, BoardSL>>(e.Message));
            }

            return JsonSerializer.Serialize(new Response<Dictionary<long, BoardSL>>(userBoards));
        }

        public string SetLimitCol(long userID, long boardID, int col, int limit)
        {
            try
            {
                boards.SetColLimit(userID, boardID, col, limit);
                return JsonSerializer.Serialize(new Response<object>());
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<object>(e.Message));
            }
        }
        public string ListBoardCol(long userID, long boardID, int col) 
        {
            Dictionary<long, TaskSL> list = new ();
            try
            {
                foreach (TaskBL task in boards.ListBoardCol(userID, boardID, col).Values)
                    list[task.Id] = new TaskSL(task);
            }
            catch (Exception e)
            {
                return JsonSerializer.Serialize(new Response<Dictionary<long, TaskSL>>(e.Message));
            }
            return JsonSerializer.Serialize(new Response<Dictionary<long, TaskSL>>(list));
        }

        public string GetBoardId(long uid, string boardName)
        {
            long boardId;
            try
            {
                boardId = boards.GetBoardId(uid,boardName);
            }
            catch (Exception ex)
            {
                return JsonSerializer.Serialize(new Response<long>(ex.Message));
            }
            return JsonSerializer.Serialize(new Response<long>(boardId));
        }


    }
}
