using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Frontend.Models;

namespace Frontend.Controllers
{
    internal class BoardController
    {
        private static readonly List<BoardListModel> _boards = new()
        {
            new BoardListModel { Id = 1, Name = "Backlog", Owner = "team@company.com" },
            new BoardListModel { Id = 2, Name = "In Progress", Owner = "dev@company.com" },
        };
        private static int _nextId = _boards.Max(b => b.Id) + 1;

        public Task<List<BoardListModel>> GetBoardsAsync()
            => Task.FromResult(_boards.ToList());

        public Task<BoardListModel> CreateBoardAsync(string name, string owner)
        {
            var board = new BoardListModel { Id = _nextId++, Name = name, Owner = owner };
            _boards.Add(board);
            return Task.FromResult(board);
        }

        public Task DeleteBoardAsync(int id)
        {
            var board = _boards.FirstOrDefault(b => b.Id == id);
            if (board != null)
                _boards.Remove(board);
            return Task.CompletedTask;
        }
    }
}