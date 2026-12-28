using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using Color = System.Windows.Media.Color;

namespace DataGateWin.Installer;

/// <summary>
/// Holiday look for the installer, matching the app: fir green accent, tinted background and falling snow
/// in December, January and February.
/// </summary>
internal static class NewYearTheme
{
    private const int FlakeCount = 70;

    public static bool IsActive => DateTime.Now.Month is 12 or 1 or 2;

    public static void ApplyPalette(Action<string, Color> setBrush, bool dark)
    {
        if (dark)
        {
            setBrush("WindowBackgroundBrush", Color.FromRgb(0x0B, 0x14, 0x24));
            setBrush("CardBackgroundBrush", Color.FromRgb(0x14, 0x1F, 0x32));
            setBrush("BorderBrushStrong", Color.FromRgb(0x3B, 0x47, 0x5A));
            setBrush("AccentBrush", Color.FromRgb(0x1A, 0x7F, 0x4F));
            setBrush("AccentBrushHover", Color.FromRgb(0x12, 0x68, 0x3F));
        }
        else
        {
            setBrush("WindowBackgroundBrush", Color.FromRgb(0xF4, 0xF9, 0xFB));
            setBrush("CardBackgroundBrush", Color.FromRgb(0xFF, 0xFF, 0xFF));
            setBrush("BorderBrushStrong", Color.FromRgb(0xBF, 0xC9, 0xC4));
            setBrush("AccentBrush", Color.FromRgb(0x12, 0x68, 0x3F));
            setBrush("AccentBrushHover", Color.FromRgb(0x0D, 0x4F, 0x30));
        }
    }

    /// <summary>Rebuilds the falling snow; clears it outside the season.</summary>
    public static void RefreshSnow(Canvas canvas, bool dark)
    {
        canvas.Children.Clear();
        if (!IsActive || canvas.ActualWidth <= 0 || canvas.ActualHeight <= 0)
            return;

        var width = canvas.ActualWidth;
        var height = canvas.ActualHeight;
        var color = dark ? Colors.White : Color.FromRgb(0x8F, 0xB4, 0xD6);
        var animate = SystemParameters.ClientAreaAnimation;
        var random = new Random(31);

        for (var i = 0; i < FlakeCount; i++)
        {
            var radius = 1.5 + random.NextDouble() * 2.5;
            var start = random.NextDouble();
            var sway = (random.NextDouble() < 0.5 ? -1 : 1) * 10.0;
            var flake = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Fill = new SolidColorBrush(color),
                Opacity = 0.2 + random.NextDouble() * 0.35,
                IsHitTestVisible = false,
                RenderTransform = new TranslateTransform(),
            };
            Canvas.SetLeft(flake, random.NextDouble() * width);
            Canvas.SetTop(flake, -radius * 2);
            canvas.Children.Add(flake);

            var transform = (TranslateTransform)flake.RenderTransform;
            if (!animate)
            {
                transform.Y = start * height;
                continue;
            }

            var seconds = 1 / (0.02 + radius * 0.012);
            var fall = new DoubleAnimation(0, height + radius * 2, TimeSpan.FromSeconds(seconds))
            {
                RepeatBehavior = RepeatBehavior.Forever,
                BeginTime = TimeSpan.FromSeconds(-start * seconds),
            };
            var drift = new DoubleAnimation(-sway, sway, TimeSpan.FromSeconds(seconds / 3))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase(),
            };
            transform.BeginAnimation(TranslateTransform.YProperty, fall);
            transform.BeginAnimation(TranslateTransform.XProperty, drift);
        }
    }
}
