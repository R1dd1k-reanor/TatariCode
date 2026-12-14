using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TatariCode
{
    public class CardModel : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public int CollectionId { get; set; }
        public int CardNumber { get; set; }
        public string Rarity { get; set; }

        private string _status;
        public string Status
        {
            get { return _status; }
            set
            {
                _status = value;
                OnPropertyChanged(); 
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}