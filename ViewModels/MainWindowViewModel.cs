using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace musicClient.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{

    public string Title { get; } = "Welcome to my youtube search agent ";

    public record struct ItemsTable(string Author, string Title, string Url, string Duration);

    public ObservableCollection<ItemsTable> ItemsList { get; } = new();

    public void AddItem(string author, string title, string duration, string url)
    {
        var data = new ItemsTable(author, title, url, duration);
        ItemsList.Add(data);
    }

    [ObservableProperty]
    private string loadingStatus = "Nothing loaded yet";
}

