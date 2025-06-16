using NotesApp.ViewModels;

namespace NotesApp.Views;

public partial class NotesPage : ContentPage
{
    /*public NotesPage()
	{
		InitializeComponent();
	}*/
    public NotesPage(NotesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

}