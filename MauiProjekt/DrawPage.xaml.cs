using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace MauiProjekt;

public partial class DrawPage : ContentPage, IDrawable
{

    List<PointF> body = new List<PointF>();

    public DrawPage()
    {
        InitializeComponent();
        Platno.Drawable = this;
    }


    void OnCanvasDrag(object sender, TouchEventArgs e)
    {
        body.Add(e.Touches[0]);
        Platno.Invalidate(); 
    }

    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.StrokeColor = Colors.Blue;
        canvas.StrokeSize = 4;
        canvas.StrokeLineCap = LineCap.Round;

        for (int i = 0; i < body.Count - 1; i++)
        {
          
            canvas.DrawLine(body[i], body[i + 1]);
        }
    }

    void OnClear(object sender, EventArgs e)
    {
        body.Clear();
        Platno.Invalidate();
    }
}