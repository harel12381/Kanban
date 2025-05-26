using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace IntroSE.Kanban.Backend.BusinessLayer.Board
{
    internal class ColumnBL
    {
        private int limit;

        public ColumnBL()
        {
            this.limit = -1;
        }

        public int Limit
        {
            get => limit;
            set
            {
                if (value < tasks.count)
                    throw new InvalidOperationException($"Cannot set limit to {value} because the column already contains {tasks.Count} tasks.");
                limit = value;
            }
        }

        public void SetLimit(int limit) { Limit = limit; }
    }
}
