using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;
using IntroSE.Kanban.Backend.BusinessLayer.User;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class BoardFacade
    {
        private Dictionary<long, LinkedList<BoardBL>> boards;
        private AuthFacade authFac;
        private long nextID;

        public BoardFacade(AuthFacade authFac) 
        {
            boards = new Dictionary<long, LinkedList<BoardBL>>();
            this.authFac = authFac;
            nextID = 0;
        }

        public BoardBL AddBoard(long uid, string name) 
        {

            //add a chack for invalid uID
            foreach (BoardBL board in boards[uid]) {
                if (board.Name == name)
                    throw new ArgumentException("There cannot be two boards with the same name");
            }

            BoardBL newBoard = new BoardBL(name, nextID);
            boards[uid].AddLast(newBoard);
            nextID++;

            return newBoard;
        }

        public void DelBoard(long uid, long bid) 
        {
            if (!boards.ContainsKey(uid))
                throw new AggregateException("User does not exsist or have no boards");

            foreach (BoardBL board in boards[uid])
            {
                if (board.Id == bid)
                {
                    boards[uid].Remove(board);
                    return;
                }
            }

            throw new ArgumentException("Board does not exsist");
        }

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
