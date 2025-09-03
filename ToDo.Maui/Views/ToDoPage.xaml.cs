
using System.Collections.ObjectModel;
using ToDo.Maui.Models;
using ToDo = ToDo.Maui.Models.ToDoItem;


namespace ToDo.Maui.Views;

public partial class ToDoPage : ContentPage
{
	public ToDoPage()
	{
		InitializeComponent();

    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadTodos();
    }
    private void LoadTodos()
    {
        var toDoItems = new ObservableCollection<ToDoItem>(ToDoRepository.GetToDoItems());
        collectionToDo.ItemsSource = toDoItems;
    }

    private void searchBar_TextChanged(object sender, TextChangedEventArgs e)
    {
        var toDoItems = new ObservableCollection<ToDoItem>(ToDoRepository.SearchToDo(((SearchBar)sender).Text));
        collectionToDo.ItemsSource = toDoItems;
    }

    private void OnCompletedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.BindingContext is ToDoItem toDoItem)
        { 
            // Update IsCompleted with the new value from checkbox
            toDoItem.IsCompleted = e.Value;

            // Save change in repository
            ToDoRepository.UpdateToDoItem(toDoItem.ToDoId, toDoItem);
        }
    }

    private void OnTodoTapped(object sender, EventArgs e)
    {
        if (sender is Grid grid && grid.BindingContext is ToDoItem selectedTodo)
        {
            Shell.Current.GoToAsync($"{nameof(DetailsPage)}?Id={selectedTodo.ToDoId}");
        }
    }

    private void OnDeleteClicked(object sender, EventArgs e)
    {
        var swipeItem = sender as SwipeItem;

        if (swipeItem?.CommandParameter is int id)
        {
            // Delete the todo from repository
            ToDoRepository.DeleteToDoIem(id);

            // Refresh the UI
            collectionToDo.ItemsSource = null;
            collectionToDo.ItemsSource = ToDoRepository.GetToDoItems();
        }
    }


    private void btnAdd_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync(nameof(AddPage));
    }

    
}