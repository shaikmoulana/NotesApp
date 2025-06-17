using NotesApp.ViewModels;

namespace NotesApp.Views;

public partial class CreateOrEditNotePage : ContentPage
{
    public CreateOrEditNotePage(CreateOrEditNoteViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}