using FluentAvalonia.UI.Controls;

namespace mList;

public partial class AddSectionDialog : ContentDialog
{
    public string? SectionName => SectionNameBox.Text;

    public AddSectionDialog()
    {
        InitializeComponent();
    }
}