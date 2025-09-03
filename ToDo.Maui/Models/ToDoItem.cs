using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Graphics;

namespace ToDo.Maui.Models
{
    public class ToDoItem : INotifyPropertyChanged
    {
        private bool _isCompleted;

        public int ToDoId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted != value)
                {
                    _isCompleted = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(Status));       // update status text
                    OnPropertyChanged(nameof(StatusColor));  // update status color
                }
            }
        }

        // Computed properties (no need to store them, just return values dynamically)
        public string Status => IsCompleted ? "✅ Completed" : "❌ Not Completed";
        public Color StatusColor => IsCompleted ? Colors.Green : Colors.Red;

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
