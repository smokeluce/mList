using FluentAvalonia.UI.Controls;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia;

namespace mList;

public class PreferencesDialog : ContentDialog
{
    public PreferencesDialog()
    {
        Title = "Preferences";
        PrimaryButtonText = "Save";
        CloseButtonText = "Cancel";

        var themeToggle = new ToggleSwitch
        {
            Content = "Enable Dark Mode",
            Margin = new Thickness(0, 0, 0, 12)
        };

        var autosaveToggle = new ToggleSwitch
        {
            Content = "Enable Autosave",
            Margin = new Thickness(0, 0, 0, 12)
        };

        Content = new StackPanel
        {
            Spacing = 8,
            Children =
            {
                themeToggle,
                autosaveToggle
            }
        };
    }
}