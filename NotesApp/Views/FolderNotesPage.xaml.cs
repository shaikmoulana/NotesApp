using NotesApp.ViewModels;

namespace NotesApp.Views;

public partial class FolderNotesPage : ContentPage
{
    public FolderNotesPage(FolderNotesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    /*protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is FolderNotesViewModel vm)
        {
            // Only reload if folderId is set
            await vm.ReloadNotesIfPossible();
        }
    }*/
}