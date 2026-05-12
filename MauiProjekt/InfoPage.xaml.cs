using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiProjekt;

public partial class InfoPage : ContentPage
{
    public InfoPage()
    {
        InitializeComponent();
        DeviceLabel.Text = $"Model: {DeviceInfo.Current.Model}";
        PlatformLabel.Text = $"Systém: {DeviceInfo.Current.Platform} {DeviceInfo.Current.VersionString}";
    }
}