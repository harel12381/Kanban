using Frontend.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Frontend.ViewModel
{
    internal class BoardViewVM : Notifiable
    {
        private ObservableCollection<TaskModel> backlogTasks;
        public ObservableCollection<TaskModel> BacklogTasks
        {
            get => backlogTasks;
            set { backlogTasks = value; RaisePropertyChanged(nameof(BacklogTasks)); }
        }
        private ObservableCollection<TaskModel> inProgressTasks;
        public ObservableCollection<TaskModel> InProgressTasks
        {
            get => inProgressTasks;
            set { inProgressTasks = value; RaisePropertyChanged(nameof(InProgressTasks)); }
        }
        private ObservableCollection<TaskModel> doneTasks;
        public ObservableCollection<TaskModel> DoneTasks
        {
            get => doneTasks;
            set { doneTasks = value; RaisePropertyChanged(nameof(DoneTasks)); }
        }

        private string boardName;
        public string BoardName
        {
            get => boardName;
            set { boardName = value; RaisePropertyChanged(nameof(BoardName)); }
        }
        private string boardOwnerName;
        public string BoardOwnerName
        {
            get => boardOwnerName;
            set { boardOwnerName = value; RaisePropertyChanged(nameof(BoardOwner)); }
        }

        public string BoardOwner { get => "This board belongs to " + boardOwnerName; }

        private ObservableCollection<string> members;
        public ObservableCollection<string> Members
        {
            get => members;
            set { members = value; RaisePropertyChanged(nameof(Members)); }
        }

        public BoardViewVM(UserModel user, BoardModel board)
        {
            this.BacklogTasks = board.Backlog;
            this.inProgressTasks = board.InProgress;
            this.doneTasks = board.Done;
            this.BoardName = board.Name;
            this.BoardOwnerName = board.Owner.Substring(board.Owner.IndexOf(':')+2);
            this.Members = board.Members;
        }
    }
}
