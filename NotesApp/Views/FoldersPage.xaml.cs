using NotesApp.ViewModels;

namespace NotesApp.Views;

public partial class FoldersPage : ContentPage
{
    public FoldersPage(FoldersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}