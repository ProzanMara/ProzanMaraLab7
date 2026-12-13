using SQLite;
using ProzanMaraLab7.Data;
using ProzanMaraLab7.Models;
using System.Globalization;

namespace ProzanMaraLab7;

public partial class ListPage : ContentPage, IQueryAttributable
{
    private readonly ShoppingListDatabase database;

    public ListPage(ShoppingListDatabase database)
    {
        InitializeComponent();
        this.database = database;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("ShopList", out var value)
            && value is ShopList slist)
        {
            BindingContext = slist;
        }
    }

    private async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        if (BindingContext is not ShopList slist)
            return;

        if (string.IsNullOrWhiteSpace(slist.Description))
        {
            await DisplayAlertAsync(
                "Date incomplete",
                "Introduceți descrierea listei de cumpărături.",
                "OK");

            return;
        }

        string budgetText = budgetEntry.Text ?? "";

        if (!decimal.TryParse(
                budgetText.Replace(',', '.'),
                NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingSign |
                NumberStyles.AllowLeadingWhite |
                NumberStyles.AllowTrailingWhite,
                CultureInfo.InvariantCulture,
                out decimal budget)
            || budget <= 0)
        {
            await DisplayAlertAsync(
                "Buget invalid",
                "Introduceți un buget mai mare decât 0.",
                "OK");

            return;
        }

        slist.Description = slist.Description.Trim();
        slist.Budget = budget;
        slist.Date = DateTime.Now;

        var lists = await database.GetShopListsAsync();

        if (lists.Any(s =>
            s.ID != slist.ID &&
            string.Equals(
                s.Description,
                slist.Description,
                StringComparison.OrdinalIgnoreCase)))
        {
            await DisplayAlertAsync(
                "Eroare",
                "Există deja o listă cu această descriere.",
                "OK");

            return;
        }

        try
        {
            await database.SaveShopListAsync(slist);

            await Shell.Current.GoToAsync("..");
        }
        catch (SQLiteException)
        {
            await DisplayAlertAsync(
                "Eroare",
                "Lista nu a putut fi salvată în baza de date.",
                "OK");
        }
    }

    private async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        if (BindingContext is not ShopList slist)
            return;

        if (slist.ID != 0)
        {
            bool confirm = await DisplayAlertAsync(
                "Confirmare",
                "Sigur doriți să ștergeți această listă?",
                "Da",
                "Nu");

            if (!confirm)
                return;

            await database.DeleteShopListAsync(slist);
        }

        await Shell.Current.GoToAsync("..");
    }
}