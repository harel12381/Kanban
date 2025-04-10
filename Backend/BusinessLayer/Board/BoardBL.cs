using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class BoardBL
    {
        private readonly long _id;
        private string _name;
        private int[] colLim = { -1, -1, -1 };

        public BoardBL(string name,long id)
        {
            _id = id;
            _name = name;
        }
        public long Id { get; }
        public string Name { get; set; }
        public int[] ColLim { get;}

        public bool SetLimit(int col, int lim) 
        {
            if ((col > colLim.Length - 1 || col<0) || lim < -1)
                return false;
            colLim[col] = lim;
            return true;
        }


    }
}
