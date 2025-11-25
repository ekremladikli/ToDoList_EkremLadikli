using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace ToDoList_EkremLadikli.Data;

public class TodoItem : INotifyPropertyChanged
{
    public string Title { get; set; } 
    public DateTime DueDate { get; set; }

    private bool _isCompleted;
    public bool IsCompleted 
    {
        get => _isCompleted;
        set
        {
            if (_isCompleted != value)
            {
                _isCompleted = value;
                OnPropertyChanged(); 
            }
        }
    }
    

    public string Id { get; set; } = Guid.NewGuid().ToString();

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}