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

            // Temporary loading page
            MainPage = new ContentPage { Content = new Label { Text = "Loading...", VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Center } };
            InitializeAsync();
        }

        private async void InitializeAsync()
        {
            try
            {
                string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "notesapp.db3");

                Database = new NotesDatabase(dbPath);
                await Database.InitializeAsync();

                MainPage = new AppShell(); // Only load the shell after DB is ready
            }
            catch (Exception ex)
            {
                MainPage = new ContentPage { Content = new Label { Text = $"Init failed: {ex.Message}", TextColor = Colors.Red } };
            }
        }
    }
}