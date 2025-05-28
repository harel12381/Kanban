using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// Represents a service layer object for a single column in a Kanban board.
    /// </summary>
    internal class ColumnSL
    {
        private int limit;
        private string title;

        /// <summary>
        /// The limit of tasks in the column.
        /// </summary>
        public int Limit { get => limit; set { this.limit = value; } }


        /// <summary>
        /// The title of the column.
        /// </summary>
        public string Title { get => title; set { this.title = value; } }









    }
}
