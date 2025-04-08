using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    internal class BoardService
    {
        private BoardFacad boards;
        public BoardService(BoardFacad boards)
        {
            this.boards = boards;
        }
        public Response<BoardSL> AddBoard(long userID, string name) 
        {
            return new Response<BoardSL>( new BoardSL(boards.AddBoard(userID, name)));
        }
        public Response<Boolean> DelBoard(long userID, long boardID) 
        {
            return new Response<Boolean>( boards.DelBoard(userID, boardID));
        }
        public Response<BoardSL> LimitCol(long userID, long boardID, int col, int limit) 
        {
            return new Response<BoardSL>( new BoardSL(boards.LimitCol(userID, boardID,col,limit)));
        }
        public Response<LinkedList<TaskSL>> ListCol(long userID, int col) 
        {
            return null;
        }


    }
}
