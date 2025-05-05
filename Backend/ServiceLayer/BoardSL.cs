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
        private long id;
        public string name { get; set; }
        public int[] colLimit { get; set; }
        public long Id { get => id; private set { this.id = value; } }

        //for Json deserialization
        public BoardSL() { }

        internal BoardSL(BoardBL board)
        {
            this.name = board.Name;
            this.colLimit = board.ColLim;
            this.id = board.Id;
        }
    }
}
