using NotesApp.Database;
using System;
using System.IO;

namespace NotesApp
{
    public partial class App : Application
    {
        public static NotesDatabase Database { get; private set; }

        public App()
        {
            InitializeComponent();

            Database = new NotesDatabase(
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "notesapp.db3"));

            MainPage = new AppShell();
        }
    }
}