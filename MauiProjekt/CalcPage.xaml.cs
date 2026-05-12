namespace MauiProjekt;

public partial class CalcPage : ContentPage
{
    string aktualniCislo = "";
    double prvniCislo = 0;
    string operace = "";

    public CalcPage()
    {
        InitializeComponent();
        VytvorTlacitka();
    }

    void VytvorTlacitka()
    {
        string[] tlacitka = { "7", "8", "9", "/", "4", "5", "6", "*", "1", "2", "3", "-", "0", ".", "=", "+" };
        int radek = 0, sloupec = 0;

        foreach (var text in tlacitka)
        {
            var btn = new Button { Text = text, Margin = 2, FontSize = 20 };
            btn.Clicked += OnBtnClicked;

            CalcGrid.Add(btn, sloupec, radek);

            sloupec++;
            if (sloupec > 3) { sloupec = 0; radek++; }
        }
    }

    void OnBtnClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        string t = btn.Text;

        if (double.TryParse(t, out _) || t == ".")
        {
            aktualniCislo += t;
            DisplayLabel.Text = aktualniCislo;
        }
        else if (t == "=")
        {
            Pocitej();
            operace = "";
        }
        else
        {
            if (aktualniCislo != "") prvniCislo = double.Parse(aktualniCislo);
            operace = t;
            aktualniCislo = "";
        }
    }

    void Pocitej()
    {
        if (aktualniCislo == "" || operace == "") return;
        double druheCislo = double.Parse(aktualniCislo);
        double vysledek = 0;

        switch (operace)
        {
            case "+": vysledek = prvniCislo + druheCislo; break;
            case "-": vysledek = prvniCislo - druheCislo; break;
            case "*": vysledek = prvniCislo * druheCislo; break;
            case "/": vysledek = druheCislo != 0 ? prvniCislo / druheCislo : 0; break;
        }

        DisplayLabel.Text = vysledek.ToString();
        aktualniCislo = vysledek.ToString();
    }

    void OnClear(object sender, EventArgs e)
    {
        aktualniCislo = "";
        prvniCislo = 0;
        operace = "";
        DisplayLabel.Text = "0";
    }
}