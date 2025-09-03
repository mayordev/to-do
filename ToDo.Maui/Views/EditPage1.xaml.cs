using ToDo.Maui.Models;

namespace ToDo.Maui.Views;

[QueryProperty(nameof(ToDoId), "Id")]
public partial class EditPage1 : ContentPage
{
    private ToDoItem _todo;


    public EditPage1()
    {
        InitializeComponent();
    }

    public string ToDoId
    {
        set
        {
            _todo = ToDoRepository.GetToDoItemById(int.Parse(value));
            if (_todo != null)
            {
                txtTitle.Text = _todo.Title;
                txtDescription.Text = _todo.Description;

            }
        }
    }


    private async void btnUpdate_Clicked(object sender, EventArgs e)
    {
        _todo.Title = txtTitle.Text;
        txtDescription.Text = txtDescription.Text;
        ToDoRepository.UpdateToDoItem(_todo.ToDoId, _todo);
        await Shell.Current.GoToAsync("//ToDoPage");
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ToDoPage");
    }
}