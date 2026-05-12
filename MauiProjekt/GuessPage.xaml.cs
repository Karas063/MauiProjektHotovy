using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiProjekt;

public partial class GuessPage : ContentPage
{
    int tajneCislo;
    int pocetPokusu = 0;

    public GuessPage()
    {
        InitializeComponent();
        NewGame(null, null); 
    }

    void NewGame(object sender, EventArgs e)
    {
        Random rnd = new Random();
        tajneCislo = rnd.Next(1, 101); 
        pocetPokusu = 0;
        ResultLabel.Text = "Nová hra";
        UserEntry.Text = "";
    }

    void OnGuessClicked(object sender, EventArgs e)
    {
        if (int.TryParse(UserEntry.Text, out int tip))
        {
            pocetPokusu++;

            if (tip < tajneCislo)
            {
                ResultLabel.Text = "Zkus větší číslo!";
            }
            else if (tip > tajneCislo)
            {
                ResultLabel.Text = "Zkus menší číslo!";
            }
            else
            {
                ResultLabel.Text = $"Správně! Počet Pokusů:  {pocetPokusu}";
                DisplayAlert( $"Uhodl jsi číslo {tajneCislo}!","Hezky","Okay");
            }
        }
        else
        {
            ResultLabel.Text = "Zadej platné číslo!";
        }

        UserEntry.Text = ""; 
    }
}