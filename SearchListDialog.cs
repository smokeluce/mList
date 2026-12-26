using FluentAvalonia.UI.Controls;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia;

namespace mList;

public class SearchListDialog : ContentDialog
{
    public SearchListDialog()
    {
        Title = "Search List";
        PrimaryButtonText = "Search";
        CloseButtonText = "Close";

        var searchBox = new TextBox
        {
            Watermark = "Enter search text...",
            Margin = new Thickness(0, 0, 0, 12)
        };

        var results = new TextBlock
        {
            Text = "Results will appear here.",
            Margin = new Thickness(0, 12, 0, 0)
        };

        Content = new StackPanel
        {
            Spacing = 8,
            Children =
            {
                searchBox,
                results
            }
        };
    }
}