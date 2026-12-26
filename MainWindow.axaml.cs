using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Controls.Primitives;

using FluentAvalonia.UI.Controls;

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
var dlg = new AddSectionDialog();
var result = await dlg.ShowAsync();

    if (result == ContentDialogResult.Primary &&
        !string.IsNullOrWhiteSpace(dlg.SectionName))
    {
        // ⭐ Now returns a Section object
        var added = SectionsRepository.AddSection(dlg.SectionName);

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

    var dlg = new ContentDialog
    {
        Title = "Delete Section",
        Content = $"Delete section \"{section.Name}\"?\nThis operation cannot be undone.",
        PrimaryButtonText = "Delete",
        CloseButtonText = "Cancel"
    };

    var result = await dlg.ShowAsync();

    if (result == ContentDialogResult.Primary)
    {
        SectionsRepository.DeleteSection(section.Id);
        LoadSections();
    }
}

    private void RenameSection()
    {
        if (SectionsList.SelectedItem is not Section section)
            return;

        var dlg = new RenameSectionDialog(section.Name);
        dlg.ShowAsync();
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

        var dlg = new AddItemDialog();
var result = await dlg.ShowAsync();

        if (result == ContentDialogResult.Primary &&
            !string.IsNullOrWhiteSpace(dlg.ItemName))
        {
            ItemsRepository.AddItem(section.Id, dlg.ItemName);
            LoadItemsForSelectedSection();
        }
    }

    private async void DeleteItem()
    {
        if (ItemsList.SelectedItem is not Item item)
            return;

        var dlg = new ContentDialog
        {
            Title = "Delete Item",
            Content = $"Delete item \"{item.Title}\"?\nThis operation cannot be undone.",
            PrimaryButtonText = "Delete",
            CloseButtonText = "Cancel"
        };

        var result = await dlg.ShowAsync();
        if (result == ContentDialogResult.Primary)
        {
            ItemsRepository.DeleteItem(item.Id);
            LoadItemsForSelectedSection();
        }
    }

    private async void RenameItem()
    {
        if (ItemsList.SelectedItem is not Item item)
            return;

        var dlg = new RenameItemDialog(item.Title);
        var result = await dlg.ShowAsync();

        if (result == ContentDialogResult.Primary &&
            !string.IsNullOrWhiteSpace(dlg.NewName))
        {
            ItemsRepository.UpdateItem(item.Id, dlg.NewName, item.Notes);
            LoadItemsForSelectedSection();
        }
    }

    // -------------------------
    // MISC
    // -------------------------

    private void OpenSearchList()
    {
        var dlg = new SearchListDialog();
        dlg.ShowAsync();
    }

    private void OpenCurrentSection()
    {
        var dlg = new CurrentSectionDialog();
        dlg.ShowAsync();
    }

    private void PrintItems()
    {
        var dlg = new ContentDialog
        {
            Title = "Print",
            Content = "Print functionality not implemented yet.",
            PrimaryButtonText = "OK"
        };

        dlg.ShowAsync();
    }

    private void ExportItems()
    {
        var dlg = new ContentDialog
        {
            Title = "Export Items",
            Content = "Export functionality not implemented yet.",
            PrimaryButtonText = "OK"
        };

        dlg.ShowAsync();
    }

    private void OpenPreferences()
    {
        var dlg = new PreferencesDialog();
        dlg.ShowAsync();
    }

    private void ShowAboutDialog()
    {
        var dlg = new ContentDialog
        {
            Title = "About mList",
            Content = "mList\nVersion 1.0\n\nA modern reimagining of the classic Delphi application.",
            PrimaryButtonText = "OK"
        };

        dlg.ShowAsync();
    }

    private void OpenDocumentation()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://your-docs-url-here",
            UseShellExecute = true
        });
    }

    private void OpenWebsite()
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://your-website-url-here",
            UseShellExecute = true
        });
    }
}