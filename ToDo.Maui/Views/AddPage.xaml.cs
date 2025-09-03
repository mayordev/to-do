using ToDo.Maui.Models;

namespace ToDo.Maui.Views;

public partial class AddPage : ContentPage
{
	public AddPage()
	{
        InitializeComponent();
    }

    private async void btnAdd_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(textTitle.Text) || string.IsNullOrWhiteSpace(textDescription.Text))
        {
            await DisplayAlert("Validation", "Both Title and Description are required.", "OK");
            return;
        }
        ToDoRepository.AddToDoItem(new Models.ToDoItem
        {
           Title = textTitle.Text,
           Description = textDescription.Text,
        }
           );

        await Shell.Current.GoToAsync($"//{nameof(ToDoPage)}");
    }

    private void btnCancel_Clicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync($"//{nameof(ToDoPage)}");
    }
}