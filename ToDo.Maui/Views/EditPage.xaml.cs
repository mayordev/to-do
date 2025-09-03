using Microsoft.Maui.ApplicationModel.Communication;
using ToDo.Maui.Models;

namespace ToDo.Maui.Views;

[QueryProperty(nameof(ToDoId), "Id")]
public partial class EditPage : ContentPage
{
    private ToDoItem _todo;


    public EditPage()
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
        if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtDescription.Text))
        {
            await DisplayAlert("Validation", "Both Title and Description are required.", "OK");
            return;
        }
        // Update the values of the current item
        _todo.Title = txtTitle.Text.Trim();
        txtDescription.Text = txtDescription.Text.Trim();

        // Call your repository update
        ToDoRepository.UpdateToDoItem(_todo.ToDoId, _todo);

        // Navigate back to the list page
        await Shell.Current.GoToAsync($"//{nameof(ToDoPage)}");
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ToDoPage");
    }

}
