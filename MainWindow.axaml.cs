using System.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Controls.Primitives;


namespace mList;

public partial class MainWindow : Window
{
    private List<Section> _sections = new();
    private List<Item> _items = new();

    private Item? _currentItem = null;
    private bool _suppressNoteSave = false;

    public MainWindow()
    {
        InitializeComponent();

        // Load sections from database (already sorted alphabetically)
        LoadSections();

        // -------------------------
        // MENU EVENTS
        // -------------------------

        bool showNotes=Settings.NotesVisible; NotesToggle.IsChecked=showNotes; NotesBox.IsVisible=showNotes; ItemsNotesGrid.RowDefinitions[3].Height=new Avalonia.Controls.GridLength(showNotes?120:0);
        NotesToggle.Click += (_, _) => { bool show=NotesToggle.IsChecked==true; Settings.NotesVisible=show; NotesBox.IsVisible=show; ItemsNotesGrid.RowDefinitions[3].Height=new Avalonia.Controls.GridLength(show?120:0); };
        MenuSearchList.Click += (_, _) => OpenSearchList();
        MenuCurrentSection.Click += (_, _) => OpenCurrentSection();
        MenuPrint.Click += (_, _) => PrintItems();
        MenuExport.Click += (_, _) => ExportItems();
        MenuPreferences.Click += (_, _) => OpenPreferences();
        MenuExit.Click += (_, _) => Close();

        // ⭐ FIX: Explicitly wire Add Section so it no longer triggers Exit
        MenuAddSection.Click += (_, _) => AddSection();

        MenuAbout.Click += (_, _) => ShowAboutDialog();
        MenuDocumentation.Click += (_, _) => OpenDocumentation();
        MenuWebsite.Click += (_, _) => OpenWebsite();

        // Items context menu
        CtxAddItem.Click += (_, _) => AddItem();
        CtxDeleteItem.Click += (_, _) => DeleteItem();
        CtxRenameItem.Click += (_, _) => RenameItem();

        // Keyboard shortcuts
        this.AddHandler(KeyDownEvent, OnKeyDown, RoutingStrategies.Tunnel);

        // Selection changes
        SectionsList.SelectionChanged += (_, _) =>
        {
            SaveNotes();
            UpdateSectionMenuState();
            LoadItemsForSelectedSection();
        };

        ItemsList.SelectionChanged += (_, _) =>
        {
            SaveNotes();
            UpdateSectionMenuState();
            LoadNotesForSelectedItem();
        };

        // Notes auto-save
        NotesBox.LostFocus += (_, _) => SaveNotes();
        NotesBox.KeyUp += (_, _) => SaveNotes();

        UpdateSectionMenuState();
    }

    private void LoadSections()
    {
        SaveNotes();

        _sections = SectionsRepository.GetSections()
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        for (int i = 0; i < _sections.Count; i++)
        {
            _sections[i].SortOrder = i;
            SectionsRepository.UpdateSectionOrder(_sections[i].Id, i);
        }

        SectionsList.ItemsSource = _sections;

        if (_sections.Count > 0)
            SectionsList.SelectedIndex = 0;

        LoadItemsForSelectedSection();
        UpdateSectionMenuState();
    }

    private void LoadItemsForSelectedSection()
    {
        SaveNotes();

        if (SectionsList.SelectedItem is not Section section)
        {
            ItemsList.ItemsSource = null;
            NotesBox.Text = "";
            _currentItem = null;
            return;
        }

        _items = ItemsRepository.GetItemsForSection(section.Id)
            .OrderBy(i => i.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

        for (int i = 0; i < _items.Count; i++)
        {
            _items[i].SortOrder = i;
            ItemsRepository.UpdateItemOrder(_items[i].Id, i);
        }

        ItemsList.ItemsSource = _items;

        if (_items.Count > 0)
            ItemsList.SelectedIndex = 0;
        else
        {
            NotesBox.Text = "";
            _currentItem = null;
        }
    }

    private void LoadNotesForSelectedItem()
    {
        _suppressNoteSave = true;

        if (ItemsList.SelectedItem is not Item item)
        {
            _currentItem = null;
            NotesBox.Text = "";
            _suppressNoteSave = false;
            return;
        }

        _currentItem = item;
        NotesBox.Text = item.Notes ?? "";

        _suppressNoteSave = false;
    }

    private void SaveNotes()
    {
        if (_suppressNoteSave || _currentItem == null)
            return;

        string newNotes = NotesBox.Text ?? "";

        if (newNotes != _currentItem.Notes)
        {
            _currentItem.Notes = newNotes;
            ItemsRepository.UpdateItem(_currentItem.Id, _currentItem.Title, newNotes);
        }
    }

    private void UpdateSectionMenuState()
    {
        bool hasSection = SectionsList.SelectedItem != null;
        bool hasItem = ItemsList.SelectedItem != null;

        MenuCurrentSection.IsEnabled = hasSection;
        MenuPrint.IsEnabled = hasSection;
        MenuExport.IsEnabled = hasSection;

        CtxDeleteItem.IsEnabled = hasItem;
        CtxRenameItem.IsEnabled = hasItem;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.F3) { OpenSearchList(); e.Handled=true; }
        if (e.Key == Key.S && e.KeyModifiers == KeyModifiers.Control)
        {
            AddSection();
            LoadSections();
            e.Handled = true;
        }

        if (e.Key == Key.R &&
            e.KeyModifiers == (KeyModifiers.Control | KeyModifiers.Alt))
        {
            RenameSection();
            LoadSections();
            e.Handled = true;
        }

        if (e.Key == Key.I && e.KeyModifiers == KeyModifiers.Control)
        {
            AddItem();
            e.Handled = true;
        }

        if (e.Key == Key.Delete && ItemsList.SelectedItem != null)
        {
            DeleteItem();
            e.Handled = true;
        }

        if (e.Key == Key.F2 && ItemsList.SelectedItem != null)
        {
            RenameItem();
            e.Handled = true;
        }
    }

    // -------------------------
    // SECTION ACTIONS
    // -------------------------

private async void AddSection()
{
var dlg = new SimpleDialog("Add Section","Enter a name for the new section:",true);
    if (await dlg.ShowDialogAsync(this) && !string.IsNullOrWhiteSpace(dlg.InputText))
    {
        // ⭐ Now returns a Section object
        var added = SectionsRepository.AddSection(dlg.InputText!);

        // Reload the list
        LoadSections();

        // ⭐ Select the newly added section
        if (added != null)
            SectionsList.SelectedItem = _sections.FirstOrDefault(s => s.Id == added.Id);
    }
}

private async void DeleteSection()
{
    if (SectionsList.SelectedItem is not Section section)
        return;

    var dlg = new SimpleDialog("Delete Section",$"Delete section \"{section.Name}\"?\nThis operation cannot be undone.");
    if (await dlg.ShowDialogAsync(this))
    {
        SectionsRepository.DeleteSection(section.Id);
        LoadSections();
    }
}

    private async void RenameSection()
    {
        if (SectionsList.SelectedItem is not Section section) return;
        var dlg = new SimpleDialog("Rename Section","New name:",true,section.Name);
        if (await dlg.ShowDialogAsync(this) && !string.IsNullOrWhiteSpace(dlg.InputText))
        { SectionsRepository.RenameSection(section.Id, dlg.InputText); LoadSections(); }
    }

    // -------------------------
    // SECTION FLYOUT HANDLERS
    // -------------------------

    private void AddSection_Click(object? sender, RoutedEventArgs e)
    {
        AddSection();
    }

    private void DeleteSection_Click(object? sender, RoutedEventArgs e)
    {
        DeleteSection();
    }

    private void RenameSection_Click(object? sender, RoutedEventArgs e)
    {
        RenameSection();
    }

    // -------------------------
    // ITEMS ACTIONS
    // -------------------------

    private async void AddItem()
    {
        if (SectionsList.SelectedItem is not Section section)
            return;

        var dlg = new SimpleDialog("Add Item","Item name:",true);
        if (await dlg.ShowDialogAsync(this) && !string.IsNullOrWhiteSpace(dlg.InputText))
        {
            ItemsRepository.AddItem(section.Id, dlg.InputText!);
            LoadItemsForSelectedSection();
        }
    }

    private async void DeleteItem()
    {
        if (ItemsList.SelectedItem is not Item item)
            return;

        var dlg = new SimpleDialog("Delete Item",$"Delete item \"{item.Title}\"?\nThis operation cannot be undone.");
        if (await dlg.ShowDialogAsync(this))
        {
            ItemsRepository.DeleteItem(item.Id);
            LoadItemsForSelectedSection();
        }
    }

    private async void RenameItem()
    {
        if (ItemsList.SelectedItem is not Item item)
            return;

        var dlg = new SimpleDialog("Rename Item","New name:",true,item.Title);
        if (await dlg.ShowDialogAsync(this) && !string.IsNullOrWhiteSpace(dlg.InputText))
        {
            ItemsRepository.UpdateItem(item.Id, dlg.InputText!, item.Notes);
            LoadItemsForSelectedSection();
        }
    }

    // -------------------------
    // MISC
    // -------------------------

    private void OpenSearchList()
    {
        var dlg = new SearchDialog(_sections, id => ItemsRepository.GetItemsForSection(id));
        dlg.Closed+=(_,_)=>{ if(dlg.Selected is {} sel){ var sec=_sections.FirstOrDefault(x=>x.Name==sel.section); if(sec!=null){SectionsList.SelectedItem=sec; LoadItemsForSelectedSection(); ItemsList.SelectedItem=_items.FirstOrDefault(i=>i.Title==sel.item);} } }; dlg.ShowDialog(this);
    }

    private void OpenCurrentSection()
    {
        var dlg = new SimpleDialog("Current Section",(SectionsList.SelectedItem as Section)?.Name ?? "None");
        _ = dlg.ShowDialogAsync(this);
    }

    private void PrintItems()
    {
        var dlg = new SimpleDialog("Print","Print functionality not implemented yet."); _ = dlg.ShowDialogAsync(this);
    }

    private async void ExportItems()
    {
        var section = SectionsList.SelectedItem as Section;
        if (section == null) return;
        var items = ItemsRepository.GetItemsForSection(section.Id);
        var picker = await StorageProvider.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions{Title="Export HTML", SuggestedFileName=section.Name+".html"});
        if (picker == null) return;
        string dark = "body{background:#111;color:#eee;font-family:sans-serif}h1{font-size:24px}"; string toggle="<button onclick=document.body.classList.toggle(\'light\')>Toggle</button><style>.light{background:#fff;color:#111}</style>";
        string html = $"<!DOCTYPE html><html><head><meta charset=utf-8><title>{section.Name}</title><style>{dark}</style></head><body><h1>{section.Name}</h1>{toggle}" + string.Join("<br>", items.Select(i=>System.Net.WebUtility.HtmlEncode(i.Title))) + "</body></html>";
        await using var stream = await picker.OpenWriteAsync();
        await stream.WriteAsync(System.Text.Encoding.UTF8.GetBytes(html));
    }

    private void OpenPreferences()
    {
        var dlg = new SimpleDialog("Preferences","Preferences coming soon.");
        _ = dlg.ShowDialogAsync(this);
    }

    private void ShowAboutDialog()
    {
        var dlg = new SimpleDialog("About mList", new StackPanel{Children={new Image{Source=new Avalonia.Media.Imaging.Bitmap(Avalonia.Platform.AssetLoader.Open(new Uri("avares://mList/Assets/mList-about-dark.png"))), Width=359}, new TextBlock{Text=$"mList\nVersion 1.1.0 Build {System.Reflection.Assembly.GetExecutingAssembly().GetCustomAttribute<System.Reflection.AssemblyInformationalVersionAttribute>()?.InformationalVersion}\n\nList / Collection Manager\nRemade in Avalonia\n\nPaul Swonger", TextAlignment=Avalonia.Media.TextAlignment.Center}}}); _ = dlg.ShowDialogAsync(this);
    }

    private void OpenDocumentation()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://github.com/smokeluce/mList#readme",
            UseShellExecute = true
        });
    }

    private void OpenWebsite()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://github.com/smokeluce/mList",
            UseShellExecute = true
        });
    }
}