using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Controls;

/// <summary>
/// Section du graphique en barres pour les quantités par catégorie
/// </summary>
public partial class BarChartSection : UserControl
{
    #region Propriétés de dépendance

    /// <summary>
    /// Données des catégories de stock pour le graphique
    /// </summary>
    public static readonly DependencyProperty CategoryStockDataProperty =
        DependencyProperty.Register(
            nameof(CategoryStockData),
            typeof(ObservableCollection<CategoryStockViewModel>),
            typeof(BarChartSection),
            new PropertyMetadata(null, OnCategoryStockDataChanged));

    /// <summary>
    /// Données des catégories de stock pour le graphique
    /// </summary>
    public ObservableCollection<CategoryStockViewModel> CategoryStockData
    {
        get => (ObservableCollection<CategoryStockViewModel>)GetValue(CategoryStockDataProperty);
        set => SetValue(CategoryStockDataProperty, value);
    }

    #endregion

    #region Couleurs de la palette Nordik Adventures

    private static readonly string[] NordikColors = new[]
    {
        "#D9A299", // Accent principal
        "#DCC5B2", // Éléments d'interface
        "#F0E4D3", // Surface secondaire
        "#B8A082", // Variation de DCC5B2
        "#E6C2A6", // Variation de F0E4D3
        "#C4958A", // Variation de D9A299
        "#A08B7A", // Plus sombre
        "#D4B8A8"  // Plus clair
    };

    #endregion

    public BarChartSection()
    {
        InitializeComponent();
        Loaded += BarChartSection_Loaded;
    }

    #region Méthodes privées

    private void BarChartSection_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateChart();
    }

    /// <summary>
    /// Gestionnaire d'événement pour les changements de données de catégorie
    /// </summary>
    private static void OnCategoryStockDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is BarChartSection control)
        {
            control.UpdateChart();
        }
    }

    /// <summary>
    /// Met à jour le graphique avec les nouvelles données
    /// </summary>
    private void UpdateChart()
    {
        BarChartCanvas.Children.Clear();

        if (CategoryStockData == null || !CategoryStockData.Any())
            return;

        var canvasWidth = BarChartCanvas.ActualWidth > 0 ? BarChartCanvas.ActualWidth : 500;
        var canvasHeight = BarChartCanvas.ActualHeight > 0 ? BarChartCanvas.ActualHeight : 250;

        if (canvasWidth <= 0 || canvasHeight <= 0)
        {
            BarChartCanvas.SizeChanged += (s, e) => UpdateChart();
            return;
        }

        var maxQuantity = CategoryStockData.Max(c => c.TotalQuantity);
        if (maxQuantity == 0) return;

        var barWidth = (canvasWidth - 40) / CategoryStockData.Count - 10; // Espacement entre les barres
        var maxBarHeight = canvasHeight - 40;

        for (int i = 0; i < CategoryStockData.Count; i++)
        {
            var category = CategoryStockData[i];
            var colorIndex = i % NordikColors.Length;
            var color = (Color)ColorConverter.ConvertFromString(NordikColors[colorIndex]);

            // Calculer la hauteur de la barre
            var barHeight = (double)category.TotalQuantity / maxQuantity * maxBarHeight;
            var barX = 20 + i * (barWidth + 10);
            var barY = canvasHeight - barHeight - 20;

            // Créer la barre
            var bar = new Rectangle
            {
                Width = barWidth,
                Height = barHeight,
                Fill = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint = new Point(0, 1),
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop(color, 0),
                        new GradientStop(Color.FromArgb(180, color.R, color.G, color.B), 1)
                    }
                },
                Stroke = new SolidColorBrush(color),
                StrokeThickness = 1,
                RadiusX = 4,
                RadiusY = 4
            };

            Canvas.SetLeft(bar, barX);
            Canvas.SetTop(bar, barY);
            BarChartCanvas.Children.Add(bar);

            // Ajouter le label de valeur au-dessus de la barre
            var valueLabel = new TextBlock
            {
                Text = category.TotalQuantity.ToString(),
                FontSize = 10,
                FontWeight = FontWeights.Medium,
                Foreground = new SolidColorBrush(color),
                HorizontalAlignment = HorizontalAlignment.Center
            };

            Canvas.SetLeft(valueLabel, barX + barWidth / 2 - 10);
            Canvas.SetTop(valueLabel, barY - 15);
            BarChartCanvas.Children.Add(valueLabel);

            // Effet d'animation au survol
            bar.MouseEnter += (s, e) =>
            {
                bar.Fill = new SolidColorBrush(color);
                bar.Effect = new System.Windows.Media.Effects.DropShadowEffect
                {
                    Color = color,
                    Direction = 315,
                    ShadowDepth = 3,
                    BlurRadius = 8,
                    Opacity = 0.6
                };
            };

            bar.MouseLeave += (s, e) =>
            {
                bar.Fill = new LinearGradientBrush
                {
                    StartPoint = new Point(0, 0),
                    EndPoint = new Point(0, 1),
                    GradientStops = new GradientStopCollection
                    {
                        new GradientStop(color, 0),
                        new GradientStop(Color.FromArgb(180, color.R, color.G, color.B), 1)
                    }
                };
                bar.Effect = null;
            };
        }

        // Ajouter les lignes de grille horizontales
        for (int i = 0; i <= 5; i++)
        {
            var gridY = canvasHeight - 20 - (i * maxBarHeight / 5);
            var gridLine = new Line
            {
                X1 = 15,
                Y1 = gridY,
                X2 = canvasWidth - 15,
                Y2 = gridY,
                Stroke = Brushes.LightGray,
                StrokeThickness = 0.5,
                Opacity = 0.5
            };

            BarChartCanvas.Children.Add(gridLine);

            // Label de valeur sur l'axe Y
            var gridValue = (int)(maxQuantity * i / 5);
            var gridLabel = new TextBlock
            {
                Text = gridValue.ToString(),
                FontSize = 9,
                Foreground = Brushes.Gray,
                VerticalAlignment = VerticalAlignment.Center
            };

            Canvas.SetLeft(gridLabel, 2);
            Canvas.SetTop(gridLabel, gridY - 6);
            BarChartCanvas.Children.Add(gridLabel);
        }
    }

    #endregion
}