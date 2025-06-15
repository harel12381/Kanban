using System.Collections.ObjectModel;
using IntroSE.Kanban.Backend.ServiceLayer;
using Frontend.Controllers;
namespace Frontend.Model
{
    internal class UserModel
    {

        public readonly long id;
        public string Email { get; private set; }

        public ObservableCollection<BoardModel> UserBoards { get; private set; }

        internal UserModel(UserSL user)
        {
            this.id = user.Id;
            Email = user.Email;
            this.UserBoards = ControllerFactory.Instance.boardController.GetBoards(this.id);
        }
    }
}
