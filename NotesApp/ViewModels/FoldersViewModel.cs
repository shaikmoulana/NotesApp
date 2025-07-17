using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Database;
using NotesApp.Models;
using NotesApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotesApp.ViewModels
{
    public partial class FoldersViewModel : ObservableObject
    {
        private readonly NotesDatabase _database;
        public ObservableCollection<Folder> Folders { get; } = new();

        [ObservableProperty]
        private Folder? selectedFolder;

        partial void OnSelectedFolderChanged(Folder? value)
        {
            if (value != null)
            {
                var navParams = new Dictionary<string, object>
                {
                    { "FolderId", value.Id },
                    { "FolderName", value.Name }
                };
                // Shell.Current.GoToAsync("///FolderNotesPage", true, navParams);
                Shell.Current.GoToAsync("FolderNotesPage", true, navParams);
                SelectedFolder = null;
            }
        }

        public IRelayCommand ShowMenuCommand { get; }
        public IRelayCommand BackCommand { get; }
        public IRelayCommand HomeCommand { get; }
        public IRelayCommand FolderCommand { get; }
        public IRelayCommand<Folder> FolderTappedCommand { get; }
        public IRelayCommand<Folder> DeleteFolderCommand { get; }
        public IRelayCommand<Folder> ShowFolderMenuCommand { get; }

        public FoldersViewModel(NotesDatabase database)
        {
            _database = database;
            ShowMenuCommand = new RelayCommand(OnShowMenu);
            BackCommand = new RelayCommand(OnBack);
            HomeCommand = new RelayCommand(OnHome);
            FolderCommand = new RelayCommand(OnFolder);
            FolderTappedCommand = new RelayCommand<Folder>(OnFolderTapped);
            DeleteFolderCommand = new AsyncRelayCommand<Folder>(DeleteFolderAsync);
            ShowFolderMenuCommand = new AsyncRelayCommand<Folder>(ShowFolderMenuAsync);
        }

        public async Task LoadFoldersAsync()
        {
            Folders.Clear();
            var folders = await _database.GetFoldersAsync();
            foreach (var folder in folders)
                Folders.Add(folder);
        }

        private async void OnShowMenu()
        {
            string action = await Shell.Current.DisplayActionSheet("Folders", "Cancel", null, "Add New Folder");
            if (action == "Add New Folder")
            {
                string folderName = await Shell.Current.DisplayPromptAsync("New Folder", "Enter folder name:");
                if (!string.IsNullOrWhiteSpace(folderName))
                {
                    var folder = new Folder { Name = folderName };
                    await _database.AddFolderAsync(folder);
                    await LoadFoldersAsync(); // Refresh list from DB
                }
            }
        }

        private async void OnBack()
        {
            await Shell.Current.GoToAsync("..");
        }

        private async void OnHome()
        {
            await Shell.Current.GoToAsync("///NotesPage");
        }

        private async void OnFolder()
        {
            await Shell.Current.GoToAsync("///FoldersPage");
        }

        private async void OnFolderTapped(Folder? folder)
        {
            if (folder != null)
            {
                var navParams = new Dictionary<string, object>
                {
                    { "FolderId", folder.Id },
                    { "FolderName", folder.Name }
                };
                //Shell.Current.GoToAsync("///FolderNotesPage", true, navParams);
                //Shell.Current.GoToAsync("FolderNotesPage", true, navParams);
                try
                {
                    await Shell.Current.GoToAsync(nameof(FolderNotesPage), true, navParams);
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlert("Navigation Error", ex.Message, "OK");
                }
            }
        }

        private async Task DeleteFolderAsync(Folder folder)
        {
            if (folder == null) return;

            bool confirm = await Shell.Current.DisplayAlert(
                "Delete Folder",
                $"Are you sure you want to delete the folder '{folder.Name}' and all its notes?",
                "Delete", "Cancel");

            if (!confirm) return;

            await _database.DeleteFolderAndNotesAsync(folder.Id);
            Folders.Remove(folder);
        }

        private async Task ShowFolderMenuAsync(Folder folder)
        {
            string action = await Shell.Current.DisplayActionSheet(
                $"Folder: {folder.Name}", "Cancel", null, "Delete");

            if (action == "Delete")
                await DeleteFolderAsync(folder);
        }
    }
}
