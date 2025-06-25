using Microsoft.Maui.Controls;
using NotesApp.ViewModels;
using System.ComponentModel;

namespace NotesApp.Views;

public partial class CreateOrEditNotePage : ContentPage
{
    public CreateOrEditNotePage(CreateOrEditNoteViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        this.Appearing += OnAppearingHandler;
    }

    public CreateOrEditNotePage()
    {
        InitializeComponent();
        this.Appearing += OnAppearingHandler;
    }

    private void OnAppearingHandler(object sender, EventArgs e)
    {
        if (BindingContext is INotifyPropertyChanged vm)
        {
            vm.PropertyChanged += Vm_PropertyChanged;
        }
    }

    private void Vm_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CreateOrEditNoteViewModel.EditorCursorPosition))
        {
            if (BindingContext is CreateOrEditNoteViewModel vm)
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    // Wait for the Editor to update its text
                    await Task.Delay(50);
                    ContentEditor.CursorPosition = vm.EditorCursorPosition;
                    ContentEditor.Focus();
                });
            }
        }
    }

    private void Editor_CursorPositionChanged(object sender, Microsoft.Maui.Controls.CursorPositionChangedEventArgs e)
    {
        if (BindingContext is CreateOrEditNoteViewModel vm)
        {
            vm.EditorCursorPosition = e.CursorPosition;
        }
    }

    private void ContentEditor_CursorPositionChanged(object sender, CursorPositionChangedEventArgs e)
    {
        if (BindingContext is CreateOrEditNoteViewModel vm)
            vm.EditorCursorPosition = e.CursorPosition;
    }
}