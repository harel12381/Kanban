using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Cross_Cutting;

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
            this.nextID = 0;
        }
        public BoardBL AddBoard(long uid, string name) 
        {
            nextID++;
            return null;
        }
        public bool DelBoard(long uid, long bid) 
        {
            return false;
        }
        public bool LimitCol(long uid, long bid, int col, int limit) 
        {
            return false;
        }
        public LinkedList<long> ListCol(long uid, int col) 
        { 
            return null;
        }
    }
}
