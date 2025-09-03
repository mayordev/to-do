using ToDo.Maui.Models;
using ToDoItem = ToDo.Maui.Models.ToDoItem;


namespace ToDo.Maui.Views;

[QueryProperty(nameof(ToDoId), "Id")]
public partial class DetailsPage : ContentPage
{
    private ToDoItem _toDoItem;

    public string ToDoId { get; set; }

    public DetailsPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!string.IsNullOrEmpty(ToDoId))
        {
            _toDoItem = ToDoRepository.GetToDoItemById(int.Parse(ToDoId));

            if (_toDoItem != null)
            {
                BindingContext = _toDoItem; // ✅ for XAML bindings
            }
        }
    }



    private async void Button_Edit(object sender, EventArgs e)
    {
        if (_toDoItem != null)
        {
            await Shell.Current.GoToAsync(
                nameof(EditPage),
                new Dictionary<string, object> { { "Id", _toDoItem.ToDoId.ToString() } }
            );
        }
    }


    private async void Button_Cancel(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
