using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    public class BoardSL
    {
        public string name;
        public int[] colLimit;
        private long id;

        internal BoardSL(BoardBL board)
        {
            this.name = board.Name;
            this.colLimit = board.ColLim;
            this.id = board.Id;
        }
        public long Id {get=>id;}

    }
}
