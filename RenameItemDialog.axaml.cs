using FluentAvalonia.UI.Controls;

namespace mList;

public partial class RenameItemDialog : ContentDialog
{
    public string NewName => NewNameBox.Text ?? "";

    // Required by Avalonia runtime loader (fixes AVLN3001)
    public RenameItemDialog()
    {
        InitializeComponent();
    }

    // Your actual constructor used by the app
    public RenameItemDialog(string currentName) : this()
    {
        NewNameBox.Text = currentName;
        NewNameBox.CaretIndex = currentName.Length;
    }
}