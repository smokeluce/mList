using FluentAvalonia.UI.Controls;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia;

namespace mList;

public class CurrentSectionDialog : ContentDialog
{
    public CurrentSectionDialog()
    {
        Title = "Current Section";
        PrimaryButtonText = "OK";

        Content = new StackPanel
        {
            Spacing = 8,
            Children =
            {
                new TextBlock
                {
                    Text = "Current section details go here.",
                    Margin = new Thickness(0, 0, 0, 12)
                },
                new TextBlock
                {
                    Text = "This will later show the active list, category, or view."
                }
            }
        };
    }
}