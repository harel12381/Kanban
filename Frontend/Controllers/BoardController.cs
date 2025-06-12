using System.Collections.Generic;
using Frontend.Model;
using Frontend.Models;

namespace Frontend.Controllers
{
    internal class BoardController
    {
        private static readonly Dictionary<string, List<BoardListModel>> _userBoards = new();
        private static int _nextId = 1;

        public List<BoardListModel> GetBoards(UserModel user)
        {
            if (!_userBoards.ContainsKey(user.Email))
                _userBoards[user.Email] = new List<BoardListModel>();

            return new List<BoardListModel>(_userBoards[user.Email]);
        }

        public BoardListModel CreateBoard(UserModel user, string name)
        {
            if (!_userBoards.ContainsKey(user.Email))
                _userBoards[user.Email] = new List<BoardListModel>();

            var board = new BoardListModel { Id = _nextId++, Name = name, Owner = user.Email };
            _userBoards[user.Email].Add(board);
            return board;
        }

        public void DeleteBoard(UserModel user, int id)
        {
            if (_userBoards.TryGetValue(user.Email, out var list))
            {
                var board = list.Find(b => b.Id == id);
                if (board != null) list.Remove(board);
            }
        }
    }
}
