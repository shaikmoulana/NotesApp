using NotesApp.ViewModels;

namespace NotesApp.Views;

public partial class NotesPage : ContentPage
{
    public NotesPage(NotesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is NotesViewModel vm)
            await vm.LoadNotesCommand.ExecuteAsync(null);
    }

    private void ImageButton_SizeChanged(object sender, EventArgs e)
    {

    }
}