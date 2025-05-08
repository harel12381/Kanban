using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.BusinessLayer.Board;

namespace IntroSE.Kanban.Backend.ServiceLayer
{
    /// <summary>
    /// Service‑layer <strong>data‑transfer object</strong> (DTO) that represents a board when serializing
    /// responses to the client/API. It contains only simple, serializable fields—no business logic.
    /// </summary>
    public class BoardSL
    {
        private long id;

        /// <summary>
        /// Board name (as provided by the user).
        /// </summary>
        public string name { get; set; }
        
        /// <summary>
        /// Per‑column task limits where index <c>i</c> corresponds to column <c>i</c>.
        /// A value of <c>-1</c> means "unlimited".
        /// </summary>
        public int[] colLimit { get; set; }

        /// <summary>
        /// Unique board identifier.
        /// </summary>
        public long Id { get => id; set { this.id = value; } }

        /// <summary>
        /// JSON‑deserialization constructor (parameterless).
        /// </summary>
        public BoardSL() { }  //for Json deserialization

        /// <summary>
        /// Initializes a new <see cref="BoardSL"/> from its business‑layer counterpart.
        /// </summary>
        /// <param name="board">The source <see cref="BoardBL"/>.</param>
        internal BoardSL(BoardBL board)
        {
            this.name = board.Name;
            this.colLimit = board.ColLim;
            this.id = board.Id;
        }
    }
}
