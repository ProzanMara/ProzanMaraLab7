using ProzanMaraLab7.Data;
using ProzanMaraLab7.Models;

namespace ProzanMaraLab7;

public partial class ListEntryPage : ContentPage
{
    readonly ShoppingListDatabase database;

    public ListEntryPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadShopListsAsync(searchBar.Text);
    }

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = new ShopList()
            });
    }

    async void OnSelectionChanged(object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage),
            new Dictionary<string, object>
            {
                ["ShopList"] = slist
            });
    }

    async void OnSearchTextChanged(object? sender,
        TextChangedEventArgs e)
    {
        await LoadShopListsAsync(e.NewTextValue);
    }

    async Task LoadShopListsAsync(string? text)
    {
        text = text?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(text))
        {
            collectionView.ItemsSource =
                await database.GetShopListsAsync();
        }
        else
        {
            collectionView.ItemsSource =
                await database.SearchShopListsAsync(text);
        }
    }
}