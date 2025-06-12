using Frontend.Model;
using Frontend.Models;
using IntroSE.Kanban.Backend.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Frontend.Controllers
{
    /// <summary>
    /// Controller responsible for all logic related to boards.
    /// It communicates with the backend BoardService to perform operations.
    /// </summary>
    internal class BoardController
    {
        private readonly BoardService _boardService;

        /// <summary>
        /// Initializes a new instance of the BoardController.
        /// </summary>
        /// <param name="boardService">The service for board operations.</param>
        public BoardController(BoardService boardService)
        {
            _boardService = boardService;
        }

        /// <summary>
        /// Retrieves all boards a user is a member of.
        /// </summary>
        /// <param name="user">The current user.</param>
        /// <returns>A list of board models.</returns>
        public List<BoardListModel> GetBoards(UserModel user)
        {
            // Get the list of board IDs the user is part of.
            string jsonResponse = _boardService.GetUserBoards(user.id);
            Response<long[]> response = JsonSerializer.Deserialize<Response<long[]>>(jsonResponse);
            if (response.ErrorMessage == null)
            {
                throw new Exception(response.ErrorMessage);
            }

            var boards = new List<BoardListModel>();
            if (response.ReturnValue != null)
            {
                // For each board ID, get the full board details.
                foreach (var boardId in response.ReturnValue)
                {
                    string boardJsonResponse = _boardService.GetBoard(boardId);
                    Response<BoardSL> boardResponse = JsonSerializer.Deserialize<Response<BoardSL>>(boardJsonResponse);
                    if (boardResponse.ErrorMessage == null || boardResponse.ReturnValue == null)
                    {
                        // Skip any boards that couldn't be loaded.
                        continue;
                    }
                    var boardSL = boardResponse.ReturnValue;
                    // Create a frontend model, passing the current user's ID to determine ownership.
                    boards.Add(new BoardListModel(boardSL, user.id));
                }
            }
            return boards;
        }

        /// <summary>
        /// Creates a new board for the user.
        /// </summary>
        /// <param name="user">The current user.</param>
        /// <param name="name">The name of the new board.</param>
        /// <returns>The newly created board model.</returns>
        public BoardListModel CreateBoard(UserModel user, string name)
        {
            string jsonResponse = _boardService.AddBoard(user.id, name);
            Response<BoardSL> response = JsonSerializer.Deserialize<Response<BoardSL>>(jsonResponse);

            if (response.ErrorMessage == null || response.ReturnValue == null)
            {
                throw new Exception(response.ErrorMessage ?? "Failed to create board.");
            }

            // Return a new model, setting its ownership based on the current user.
            return new BoardListModel(response.ReturnValue, user.id);
        }

        /// <summary>
        /// Deletes a board.
        /// </summary>
        /// <param name="user">The user requesting the deletion.</param>
        /// <param name="boardId">The ID of the board to delete.</param>
        public void DeleteBoard(UserModel user, int boardId)
        {
            string jsonResponse = _boardService.DelBoard(user.id, boardId);
            Response<object> response = JsonSerializer.Deserialize<Response<object>>(jsonResponse);
            if (response.ErrorMessage == null)
            {
                throw new Exception(response.ErrorMessage);
            }
        }
    }
}
