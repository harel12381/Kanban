using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.BusinessLayer.User;
using Microsoft.VisualBasic;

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

            if (!boards.ContainsKey(uid) || boards[uid] == null)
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
                    if (board.Name == name)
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

        public TaskBL AddTask(long uid, long bid, String title, String desc, DateOnly dueDate)
        {
<<<<<<< Updated upstream
            UserExceptionCheck(uid);

            foreach (BoardBL board in boards[uid])
                if (board.Id == bid)
                    return board.AddTask(title, desc, dueDate);

            throw new InvalidOperationException("Board does not exsist");
        }

        public TaskBL DelTask(long uid, long bid, long tid)
        {
            UserExceptionCheck(uid);

            foreach (BoardBL board in boards[uid])
                if (board.Id == bid)
                    board.DelTask(tid);

            throw new InvalidOperationException("Board does not exsist");
=======
            return GetBoard(uid, bid).AddTask(title, desc, dueDate);
        }

        public void DelTask(long uid, long bid, long tid)
        {
            GetBoard(uid, bid).DelTask(tid);
>>>>>>> Stashed changes
        }

        public TaskBL EditTask(long uid, long bid, long tid, DateOnly dueDate, String title, String desc)
        {
<<<<<<< Updated upstream
            UserExceptionCheck(uid);

            foreach (BoardBL board in boards[uid])
                if (board.Id == bid)
                    board.EditTask(tid, dueDate, title, desc);
            
            throw new InvalidOperationException("Board does not exsist");
=======
            return GetBoard(uid, bid).EditTask(tid, dueDate, title, desc);
>>>>>>> Stashed changes
        }

        public void ProgressTask(long uid, long bid, long tid)
        {
<<<<<<< Updated upstream
            UserExceptionCheck(uid);

            foreach (BoardBL board in boards[uid])
                if (board.Id == bid)
                    board.ProgressTask(tid);

            throw new InvalidOperationException("Board does not exsist");
=======
            GetBoard(uid, bid).ProgressTask(tid);
>>>>>>> Stashed changes
        }

        public TaskBL GetTask(long uid, long bid, long tid)
        {
<<<<<<< Updated upstream
            UserExceptionCheck(uid);

            foreach (BoardBL board in boards[uid])
                if (board.Id == bid)
                    return board.GetTask(tid);

            throw new InvalidOperationException("Board does not exsist");
        }
=======
            return GetBoard(uid, bid).GetTask(tid);
        }

>>>>>>> Stashed changes
        public void SetColLimit(long uid, long bid, int col, int limit) 
        {
            if (!boards.ContainsKey(uid))
                throw new AggregateException("User does not exsist or have no boards");

            foreach (BoardBL board in boards[uid])
            {
                if (board.Id == bid)
                {
                    boards[uid].SetColLimit(col, limit);
                    return;
                }
            }

            throw new ArgumentException("Board does not exsist");
        }

        public LinkedList<UserBL> ListCol(long uid, int col) 
        {
            if (!boards.ContainsKey(uid))
                throw new AggregateException("User does not exsist or have no boards");

            LinkedList<UserBL> list = new LinkedList<UserBL>();
            
            foreach (BoardBL board in boards[uid])
            {
                foreach (UserBL Task in board.ListBoardCol(col))
                {
                    list.AddLast(Task);
                }
            }

            return list;
        }

    }
}
