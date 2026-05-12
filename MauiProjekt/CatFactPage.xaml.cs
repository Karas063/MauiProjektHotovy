using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiProjekt;

public partial class CatFactPage : ContentPage
{
    public CatFactPage()
    {
        InitializeComponent();
    }

    async void OnGetFactClicked(object sender, EventArgs e)
    {
        HttpClient klient = new HttpClient();

        try
        {
            string data = await klient.GetStringAsync("https://catfact.ninja/fact");


            int zacatek = data.IndexOf(":\"") + 2;
            int konec = data.IndexOf("\",\"");

            string cistyFakt = data.Substring(zacatek, konec - zacatek);

            FactLabel.Text = cistyFakt;
        }
        catch
        {
            FactLabel.Text = "Chyba: Zkontroluj internet!";
        }
    }
}