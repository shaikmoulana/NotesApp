using NotesApp.ViewModels;

namespace NotesApp.Views;

public partial class NoteDetailsPage : ContentPage
{
    public NoteDetailsPage(NoteDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}