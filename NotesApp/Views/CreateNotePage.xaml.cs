using NotesApp.Services;

namespace NotesApp.Views;

public partial class CreateNotePage : ContentPage
{
	public CreateNotePage()
	{
		InitializeComponent();
        BindingContext = new CreateNoteViewModel(
           // Use MAUI's DI to resolve the service
           Application.Current.Handler.MauiContext.Services.GetService<ApiNotesService>()
       );
    }
}