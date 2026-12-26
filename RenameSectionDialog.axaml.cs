using FluentAvalonia.UI.Controls;

namespace mList;

public partial class RenameSectionDialog : ContentDialog
{
    public string? NewName => NewNameBox.Text;

    // Required by Avalonia runtime loader (fixes AVLN3001)
    public RenameSectionDialog()
    {
        InitializeComponent();
    }

    // Actual constructor used by the app
    public RenameSectionDialog(string currentName) : this()
    {
        NewNameBox.Text = currentName;
        NewNameBox.CaretIndex = currentName.Length;
    }
}