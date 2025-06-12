using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Frontend.Model;
using Frontend.Models;

namespace Frontend.Controllers
{
    internal class BoardController
    {
        // In-memory store per user
        private static readonly Dictionary<string, List<BoardListModel>> _userBoards = new();
        private static int _nextId = 1;

        public Task<List<BoardListModel>> GetBoardsAsync(string ownerEmail)
        {
            if (!_userBoards.ContainsKey(ownerEmail))
                _userBoards[ownerEmail] = new List<BoardListModel>();

            // Return a copy to avoid external mutation
            var list = _userBoards[ownerEmail]
                .Select(b => new BoardListModel { Id = b.Id, Name = b.Name, Owner = b.Owner })
                .ToList();
            return Task.FromResult(list);
        }

        public Task<BoardListModel> CreateBoardAsync(string ownerEmail, string name)
        {
            if (!_userBoards.ContainsKey(ownerEmail))
                _userBoards[ownerEmail] = new List<BoardListModel>();

            var board = new BoardListModel { Id = _nextId++, Name = name, Owner = ownerEmail };
            _userBoards[ownerEmail].Add(board);
            return Task.FromResult(board);
        }

        public Task DeleteBoardAsync(string ownerEmail, int id)
        {
            if (_userBoards.TryGetValue(ownerEmail, out var list))
            {
                var board = list.FirstOrDefault(b => b.Id == id);
                if (board != null) list.Remove(board);
            }
            return Task.CompletedTask;
        }
    }
}