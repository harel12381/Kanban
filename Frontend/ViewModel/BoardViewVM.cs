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
        public ObservableCollection<string> TestItems { get; } =
            new ObservableCollection<string> { "Card1", "Card2", "Card3", "Card4", "Card5", "Card6", "Card7", "Card8", "Card9", "Card10" };

        public BoardViewVM()
        {

        }
    }
}
