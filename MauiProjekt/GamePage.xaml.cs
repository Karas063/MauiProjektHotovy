namespace MauiProjekt;

public partial class GamePage : ContentPage
{
    List<Point> had = new List<Point>();
    int jidloR, jidloS;
    string smer = "D";
    int skore = 0;
    bool hrajeSe = false;

    public GamePage()
    {
        InitializeComponent();

        for (int i = 0; i < 20; i++)
        {
            GameGrid.RowDefinitions.Add(new RowDefinition());
            GameGrid.ColumnDefinitions.Add(new ColumnDefinition());
        }
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
#if WINDOWS
        var window = App.Current.Windows[0].Handler.PlatformView as Microsoft.UI.Xaml.Window;
        window.Content.KeyDown += (s, e) =>
        {
            var k = e.Key.ToString().ToUpper();
            if (k == "W" && smer != "S") smer = "W";
            if (k == "S" && smer != "W") smer = "S";
            if (k == "A" && smer != "D") smer = "A";
            if (k == "D" && smer != "A") smer = "D";
        };
#endif
    }

    async void OnStart(object sender, EventArgs e)
    {
        if (hrajeSe) return;
        hrajeSe = true;
        skore = 0;
        smer = "D";
        ScoreLabel.Text = "Skóre: 0";

        had.Clear();
        had.Add(new Point(10, 10)); 
        had.Add(new Point(10, 9));
        had.Add(new Point(10, 8));

        VytvorJidlo();

        while (hrajeSe)
        {
            await Task.Delay(150);

            var hlava = had[0];
            var novaHlava = new Point(hlava.X, hlava.Y);
            if (smer == "W") novaHlava.Y--;
            if (smer == "S") novaHlava.Y++;
            if (smer == "A") novaHlava.X--;
            if (smer == "D") novaHlava.X++;

            if (novaHlava.X < 0 || novaHlava.X > 19 || novaHlava.Y < 0 || novaHlava.Y > 19 || had.Contains(novaHlava))
            {
                hrajeSe = false;
                break;
            }

            had.Insert(0, novaHlava);

            if (novaHlava.Y == jidloR && novaHlava.X == jidloS)
            {
                skore++;
                ScoreLabel.Text = $"Skóre: {skore}";
                VytvorJidlo();
            }
            else
            {
                had.RemoveAt(had.Count - 1);
            }

            Vykresli();
        }
        await DisplayAlert("Game Over", "Had narazil!", "OK");
    }

    void Vykresli()
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            GameGrid.Children.Clear();

            var j = new BoxView { Color = Colors.Red, Margin = 1 };
            GameGrid.Add(j, jidloS, jidloR);

            foreach (var p in had)
            {
                var h = new BoxView { Color = Colors.Lime, Margin = 1 };
                GameGrid.Add(h, (int)p.X, (int)p.Y);
            }
        });
    }

    void VytvorJidlo()
    {
        var rnd = new Random();
        jidloR = rnd.Next(0, 20);
        jidloS = rnd.Next(0, 20);
    }
}