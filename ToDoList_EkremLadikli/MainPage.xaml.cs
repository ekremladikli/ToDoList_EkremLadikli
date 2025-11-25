using System.Collections.ObjectModel;
using ToDoList_EkremLadikli.Data;

namespace ToDoList_EkremLadikli;

public partial class MainPage : ContentPage
{
    ObservableCollection<TodoItem> tasks = new ObservableCollection<TodoItem>();

    public MainPage()
    {
        InitializeComponent();
        
        
        TodoList.ItemsSource = tasks;
        DueDatePicker.MinimumDate = DateTime.Today;
    }
    private void OnAddClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            ErrorLabel.Text = "Hata: Lütfen bir görev başlığı girin!";
            ErrorLabel.IsVisible = true;
            return;
        }
        
        if (DueDatePicker.Date < DateTime.Today)
        {
            ErrorLabel.Text = "Hata: Geçmişe dönük görev ekleyemezsiniz!";
            ErrorLabel.IsVisible = true;
            return;
        }
        
        ErrorLabel.IsVisible = false;
        
        var newItem = new TodoItem
        {
            Title = TitleEntry.Text,
            DueDate = DueDatePicker.Date,
            IsCompleted = false
        };
        
        tasks.Add(newItem);
        

        TitleEntry.Text = string.Empty;
        TitleEntry.Unfocus(); 
    }
    
    private void OnDeleteClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        if (button.CommandParameter is TodoItem item)
        {
            tasks.Remove(item);
        }
    }
}