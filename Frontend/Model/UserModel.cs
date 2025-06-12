using System.Collections.ObjectModel;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace Frontend.Model
{
    internal class UserModel
    {

        public readonly long id;
        public string Email { get; private set; }

        /// change Object to BoardModel when BoardModel is defined
        public ObservableCollection<Object> UserBoards { get; private set; }

        internal UserModel(UserSL user)
        {
            this.id = user.Id;
            Email = user.Email;
            //Set UserBoards to the user board list
        }
    }
}
