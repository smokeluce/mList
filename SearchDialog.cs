using Avalonia.Controls;
using Avalonia.Layout;
using System;
using System.Collections.Generic;
using System.Linq;
namespace mList;
public class SearchDialog : Window
{
    public (string section,string item)? Selected {get; private set;}
    public SearchDialog(List<Section> sections, Func<int,List<Item>> getItems)
    {
        Title="Search List"; Width=560; Height=520; WindowStartupLocation=WindowStartupLocation.CenterOwner;
        var box=new TextBox{Watermark="Search For:"};
        var only=new CheckBox{Content="Return only items in section:"};
        var combo=new ComboBox{ItemsSource=sections.Select(s=>s.Name).ToList(), SelectedIndex=sections.Count>0?0:-1};
        var results=new ListBox();
        void Run(){
            string q=box.Text??""; var hits=new List<string>();
            foreach(var s in sections){
                if(only.IsChecked==true && combo.SelectedItem?.ToString()!=s.Name) continue;
                foreach(var i in getItems(s.Id))
                    if(q.Length>0 && i.Title.Contains(q,StringComparison.OrdinalIgnoreCase)) hits.Add($"{i.Title}\t{(i.Title==q?"Exact Match":"Close Match")}\t{s.Name}");
            }
            hits.Insert(0,"Item Name:\tMatch Type:\tIn Section:"); if(hits.Count==1) hits.Add("There are no items to display."); results.ItemsSource=hits;
        }
        box.TextChanged+=(_,_)=>Run(); only.Click+=(_,_)=>Run(); combo.SelectionChanged+=(_,_)=>Run();
        var top=new StackPanel{Spacing=8,Children={box,new StackPanel{Orientation=Orientation.Horizontal,Spacing=8,Children={only,combo}}}};
        var panel=new Grid{Margin=new Avalonia.Thickness(16),RowDefinitions=new RowDefinitions("Auto,*")};
        Grid.SetRow(top,0); Grid.SetRow(results,1); results.Margin=new Avalonia.Thickness(0,12,0,0);
        panel.Children.Add(top); panel.Children.Add(results);
        results.DoubleTapped+=(_,_)=>{ var sel=results.SelectedItem?.ToString(); if(sel!=null && sel.Contains("\t")){var parts=sel.Split('\t'); if(parts.Length>=3){Selected=(parts[2],parts[0]); Close();}}}; Content=panel; Opened+=(_,_)=>box.Focus(); Run();
    }
}
