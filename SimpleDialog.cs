using Avalonia.Controls;
using Avalonia.Layout;
using System.Threading.Tasks;
namespace mList;
public class SimpleDialog : Window
{
    public string? InputText { get; private set; }
    public bool Confirmed { get; private set; }
    private readonly TextBox? _box;
    public SimpleDialog(string title, object content, bool input=false, string initial="")
    {
        Title=title; Width=460; Height=input?200:378; WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var ok=new Button{Content="OK"}; var cancel=new Button{Content="Cancel"};
        ok.Click+=(_,_)=>{Confirmed=true; InputText=_box?.Text; Close();};
        cancel.Click+=(_,_)=>Close();
        var buttons=new StackPanel{Orientation=Orientation.Horizontal, Spacing=8, HorizontalAlignment=HorizontalAlignment.Right, Children={ok,cancel}};
        var panel=new StackPanel{Margin=new Avalonia.Thickness(16), Spacing=12};
        if(content is Control c) panel.Children.Add(c); else panel.Children.Add(new TextBlock{Text=content?.ToString(), TextWrapping=Avalonia.Media.TextWrapping.Wrap});
        if(input){_box=new TextBox{Text=initial}; _box.KeyDown+=(_,e)=>{if(e.Key==Avalonia.Input.Key.Enter){Confirmed=true; InputText=_box.Text; Close();}}; panel.Children.Add(_box);}
        panel.Children.Add(buttons);
        Content=panel; Opened+=(_,_)=>_box?.Focus();
    }
    public async Task<bool> ShowDialogAsync(Window owner){ await ShowDialog(owner); return Confirmed; }
}
