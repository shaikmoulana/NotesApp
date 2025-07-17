using NotesApp.ViewModels;

namespace NotesApp.Views;
[QueryProperty(nameof(FolderId), "FolderId")]
[QueryProperty(nameof(FolderName), "FolderName")]
public partial class FolderNotesPage : ContentPage
{
    public int FolderId { get; set; }
    public string FolderName { get; set; }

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