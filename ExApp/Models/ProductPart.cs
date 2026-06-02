using Avalonia.Media.Imaging;
using Avalonia.Platform;
using System;
using System.Collections.Generic;

namespace ExApp.Models;

public partial class Product
{
    public Bitmap? Image
    {
        get
        {
            try
            {
                return new Bitmap(AssetLoader.Open(new Uri($"avares://ExApp/Assets/{Photo}")));

            }
            catch (Exception)
            {
                return new Bitmap(AssetLoader.Open(new Uri($"avares://ExApp/Assets/picture.png")));
            }
        }
    }

}
