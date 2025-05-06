using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.BusinessLayer.User;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class BoardFacade
    {
        private Dictionary<long, Dictionary<long,BoardBL>> boards;
        private AuthFacade authFac;
        private long nextID;

        public BoardFacade(AuthFacade authFac) 
        {
            boards = new Dictionary<long, Dictionary<long,BoardBL>>();
            this.authFac = authFac;
            nextID = 0;
        }

        private void UserExceptionCheck(long uid)
        {
            if (!authFac.IsLoggedIn(uid))
                throw new InvalidOperationException("User isn't logged in");

            if (!boards.ContainsKey(uid))
                throw new InvalidOperationException("User have no boards");
        }

        public BoardBL AddBoard(long uid, string name) 
        {
            if (!authFac.IsLoggedIn(uid))
                throw new InvalidOperationException("User isn't logged in");

            if (!boards.ContainsKey(uid))
                boards[uid] = new Dictionary<long,BoardBL>();

            if (boards[uid] != null)
                foreach (BoardBL board in boards[uid].Values)
                    if (string.Equals(board.Name, name, StringComparison.OrdinalIgnoreCase))
                        throw new ArgumentException("There cannot be two boards with the same name");

            BoardBL newBoard = new BoardBL(nextID, name);
            boards[uid][nextID] = newBoard;
            nextID++;

            return newBoard;
        }

        public void DelBoard(long uid, long bid) 
        {
            UserExceptionCheck(uid);
            if (!boards[uid].ContainsKey(bid))
                throw new InvalidOperationException("User does not have such board");
            boards[uid].Remove(bid);
        }

        public Dictionary<long, BoardBL> ListBoards(long uid)
        {
            UserExceptionCheck(uid);
            return boards[uid];
        }

        public BoardBL GetBoard(long uid, long bid)
        {
            UserExceptionCheck(uid);
            if (!boards[uid].ContainsKey(bid))
                throw new InvalidOperationException("User does not have such board");
            return boards[uid][bid];
        }

<<<<<<< HEAD
        public long GetBoardId(long userID,string name)
        {
            if (!boards.ContainsKey(userID))
                throw new InvalidOperationException("User does not have any boards");

            foreach (BoardBL board in boards[userID].Values)
                if (board.Name == name)
                    return board.Id;

            throw new InvalidOperationException("User does not have such board");
        }

        public TaskBL AddTask(long uid, long bid, String title, String desc, DateOnly dueDate)
=======
        public TaskBL AddTask(long uid, long bid, String title, String desc, DateTime dueDate)
>>>>>>> develop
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
                    
            return list;
        }

        public Dictionary<long, TaskBL> ListBoardCol(long uid, long bid, int col) 
        {
            return GetBoard(uid, bid).ListBoardCol(col);
        }

    }
}
