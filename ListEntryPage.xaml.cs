using TulanDavidLab7.Data;
using TulanDavidLab7.Models;

namespace TulanDavidLab7;

public partial class ListEntryPage : ContentPage
{
    readonly IShopListService service;
    List<ShopList> allLists = [];

    public ListEntryPage(IShopListService service)
    {
        InitializeComponent();
        this.service = service;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            await DisplayAlertAsync("Fără conexiune",
                "Verificați conexiunea la internet.", "OK");
            return;
        }

        try
        {
            allLists = (await service.GetShopListsAsync())
                .OrderByDescending(s => s.Date).ToList();
            ApplyFilter();
        }
        catch (HttpRequestException ex)
        {
            await DisplayAlertAsync("Eroare",
                $"Listele nu au putut fi încărcate: {ex.Message}", "OK");
        }
    }

    void ApplyFilter()
    {
        string text = searchBar.Text ?? string.Empty;
        collectionView.ItemsSource = string.IsNullOrEmpty(text)
            ? allLists
            : allLists.Where(s => s.Description.Contains(text,
                StringComparison.OrdinalIgnoreCase)).ToList();
    }

    void OnSearchTextChanged(object? sender, TextChangedEventArgs e) => ApplyFilter();

    async void OnShopListAddedClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = new ShopList()
        });
    }

    async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ShopList slist)
            return;

        collectionView.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(ListPage), new Dictionary<string, object>
        {
            ["ShopList"] = slist
        });
    }
}