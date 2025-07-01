using NotesApp.ViewModels;

namespace NotesApp.Views;

public partial class FoldersPage : ContentPage
{
    public FoldersPage(FoldersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is FoldersViewModel vm)
            await vm.LoadFoldersAsync();
    }
}