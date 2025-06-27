using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NotesApp.Views;
using NotesApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotesApp.ViewModels
{
    public partial class FolderNotesViewModel : ObservableObject, IQueryAttributable
    {
        public ObservableCollection<Note> Notes { get; } = new();
        public string FolderName { get; set; }

        public IRelayCommand AddNoteCommand { get; }

        private int _folderId;

        public FolderNotesViewModel()
        {
            AddNoteCommand = new RelayCommand(OnAddNote);
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("FolderId", out var folderIdObj) && folderIdObj is int folderId)
            {
                _folderId = folderId;
                // Load notes for this folder
            }
            if (query.TryGetValue("FolderName", out var folderNameObj) && folderNameObj is string folderName)
            {
                FolderName = folderName;
            }
        }

        private async void OnAddNote()
        {
            await Shell.Current.GoToAsync($"{nameof(CreateOrEditNotePage)}?folderId={_folderId}");
        }
    }
}
