using NotesApp.Views;

namespace NotesApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(CreateOrEditNotePage), typeof(CreateOrEditNotePage));
            //Routing.RegisterRoute("FolderNotesPage", typeof(FolderNotesPage));
            Routing.RegisterRoute(nameof(FolderNotesPage), typeof(FolderNotesPage));


        }
    }
}
