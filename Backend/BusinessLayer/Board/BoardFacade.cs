using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.BusinessLayer.User;
using log4net;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class BoardFacade
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);

        private Dictionary<long, Dictionary<long,BoardBL>> boards;
        private AuthFacade authFac;
        private long nextID;

        public BoardFacade(AuthFacade authFac) 
        {
            boards = new Dictionary<long, Dictionary<long,BoardBL>>();
            this.authFac = authFac;
            nextID = 0;
            Log.Info("BoardFacade created successfully.");
        }

        private void UserExceptionCheck(long uid)
        {
            if (!authFac.IsLoggedIn(uid))
            {
                Log.Error($"Critical error: User with id {uid} isn't logged in.");
                throw new InvalidOperationException("User isn't logged in");
            }
            if (!boards.ContainsKey(uid))
            {
                Log.Error($"Critical error: User with {uid} have no boards.");
                throw new InvalidOperationException("User have no boards");
            }
        }

        public BoardBL AddBoard(long uid, string name) 
        {
            if (!authFac.IsLoggedIn(uid))
            {
                Log.Error($"Critical error: User with id {uid} isn't logged in.");
                throw new InvalidOperationException("User isn't logged in");
            }
            if (!boards.ContainsKey(uid))
            {
                Log.Info($"User with id {uid} adding board for the first time, did not have board hashmap - created a new one.");
                boards[uid] = new Dictionary<long, BoardBL>();
            }

            if (boards[uid] != null)
                foreach (BoardBL board in boards[uid].Values)
                    if (string.Equals(board.Name, name, StringComparison.OrdinalIgnoreCase))
                    {
                        Log.Error($"Critical error: There cannot be two boards with the same name {name}.");
                        throw new ArgumentException("There cannot be two boards with the same name");
                    }

            BoardBL newBoard = new BoardBL(nextID, name);
            boards[uid][nextID] = newBoard;
            Log.Info($"User with id {uid} added a new board with id {nextID} and name {name}.");
            nextID++;

            return newBoard;
        }

        public void DelBoard(long uid, long bid) 
        {
            UserExceptionCheck(uid);
            if (!boards[uid].ContainsKey(bid))
            {
                Log.Error($"Critical error: User with id {uid} does not have board with id {bid}.");
                throw new InvalidOperationException("User does not have such board");
            }
            boards[uid].Remove(bid);
            Log.Info($"User with id {uid} deleted board with id {bid}.");
        }

        public Dictionary<long, BoardBL> ListBoards(long uid)
        {
            UserExceptionCheck(uid);
            Log.Info($"User with id {uid} listed all boards.");
            return boards[uid];
        }

        public BoardBL GetBoard(long uid, long bid)
        {
            UserExceptionCheck(uid);
            if (!boards[uid].ContainsKey(bid))
            {
                Log.Error($"Critical error: User with id {uid} does not have board with id {bid}.");
                throw new InvalidOperationException("User does not have such board");
            }
            Log.Info($"User with id {uid} got board with id {bid}.");
            return boards[uid][bid];
        }

        public long GetBoardId(long userID,string name)
        {
            UserExceptionCheck(userID);

            foreach (BoardBL board in boards[userID].Values)
                if (board.Name == name)
                {
                    Log.Info($"User with id {userID} got the ID of the board with name {name}.");
                    return board.Id;
                }
            
            Log.Error($"Critical error: User with id {userID} does not have board with name {name}.");
            throw new InvalidOperationException("User does not have such board");
        }

        public TaskBL AddTask(long uid, long bid, String title, String desc, DateTime dueDate)
        {
            return GetBoard(uid, bid).AddTask(title, desc, dueDate);
        }

        public void DelTask(long uid, long bid, long tid)
        {
            GetBoard(uid, bid).DelTask(tid);
        }

        public TaskBL EditTask(long uid, long bid, long tid, DateTime dueDate, String title, String desc)
        {
            return GetBoard(uid, bid).EditTask(tid, dueDate, title, desc);
        }

        public void ProgressTask(long uid, long bid, long tid)
        {
            GetBoard(uid, bid).ProgressTask(tid);
        }

        public TaskBL GetTask(long uid, long bid, long tid)
        {
            return GetBoard(uid, bid).GetTask(tid);
        }

        public void SetColLimit(long uid, long bid, int col, int limit) 
        {
            GetBoard(uid, bid).SetColLimit(col, limit);
        }

        public LinkedList<TaskBL> GetAllInProgress(long uid)
        {
            UserExceptionCheck(uid);
            LinkedList<TaskBL> list = new LinkedList<TaskBL>();
            
            foreach (BoardBL board in boards[uid].Values)
                if (board.ListBoardCol(1).Count != 0)
                    foreach (TaskBL task in ListBoardCol(uid, board.Id, 1).Values)
                        list.AddLast(task);

            Log.Info($"User with id {uid} listed all tasks in progress.");
            return list;
        }

        public Dictionary<long, TaskBL> ListBoardCol(long uid, long bid, int col) 
        {
            return GetBoard(uid, bid).ListBoardCol(col);
        }

    }
}
