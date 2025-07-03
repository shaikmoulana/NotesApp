using CommunityToolkit.Maui.Views;

namespace NotesApp.Views;

public partial class ReminderPopup : Popup
{
    public DateTime? SelectedDateTime { get; private set; }

    public ReminderPopup(DateTime? initialDate = null, TimeSpan? initialTime = null)
    {
        InitializeComponent();
        DatePicker.Date = initialDate ?? DateTime.Today;
        TimePicker.Time = initialTime ?? DateTime.Now.TimeOfDay;
    }

    private void OnSetClicked(object sender, EventArgs e)
    {
        var selectedDateTime = DatePicker.Date + TimePicker.Time;
        Close(selectedDateTime); // This will return the value to the caller
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Close(null);
    }
}