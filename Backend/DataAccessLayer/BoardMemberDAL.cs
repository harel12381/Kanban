using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using log4net;

namespace IntroSE.Kanban.Backend.DataAccessLayer
{
    internal class BoardMemberDAL
    {
        private static readonly ILog Log = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType);
        
        public static readonly string BoardIdColumnName = "BoardID";
        public static readonly string UserIdColumnName = "UserID";

        private readonly BoardMemberController controller = new BoardMemberController();
        private long boardId;
        private long userId;

        private bool isPersistent = false;

        public long BoardId { get => boardId; private set => boardId = value; }
        public long UserId { get => userId; private set => userId = value; }

        public BoardMemberDAL(long boardId, long userId)
        {
            Log.Info($"Creating BoardMemberDAL with BoardId: {boardId}, UserId: {userId}");
            BoardId = boardId;
            UserId = userId;
        }

    }
}
