using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Controls;

/// <summary>
/// Section du graphique linéaire pour l'évolution temporelle des stocks
/// </summary>
public partial class LineChartSection : UserControl
{
    #region Propriétés de dépendance

    /// <summary>
    /// Données de tendance temporelle pour le graphique
    /// </summary>
    public static readonly DependencyProperty TrendDataProperty =
        DependencyProperty.Register(
            nameof(TrendData),
            typeof(ObservableCollection<StockTrendData>),
            typeof(LineChartSection),
            new PropertyMetadata(null, OnTrendDataChanged));

    /// <summary>
    /// Données de tendance temporelle pour le graphique
    /// </summary>
    public ObservableCollection<StockTrendData> TrendData
    {
        get => (ObservableCollection<StockTrendData>)GetValue(TrendDataProperty);
        set => SetValue(TrendDataProperty, value);
    }

    #endregion

    public LineChartSection()
    {
        InitializeComponent();
        Loaded += LineChartSection_Loaded;
    }

    #region Méthodes privées

    private void LineChartSection_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateChart();
    }

    /// <summary>
    /// Gestionnaire d'événement pour les changements de données de tendance
    /// </summary>
    private static void OnTrendDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is LineChartSection control)
        {
            control.UpdateChart();
        }
    }

    /// <summary>
    /// Met à jour le graphique avec les nouvelles données
    /// </summary>
    private void UpdateChart()
    {
        LineChartCanvas.Children.Clear();

        if (TrendData == null || !TrendData.Any())
            return;

        var canvasWidth = LineChartCanvas.ActualWidth > 0 ? LineChartCanvas.ActualWidth : 500;
        var canvasHeight = LineChartCanvas.ActualHeight > 0 ? LineChartCanvas.ActualHeight : 250;

        if (canvasWidth <= 0 || canvasHeight <= 0)
        {
            LineChartCanvas.SizeChanged += (s, e) => UpdateChart();
            return;
        }

        var maxValue = TrendData.Max(t => t.Value);
        var minValue = TrendData.Min(t => t.Value);
        var valueRange = maxValue - minValue;

        if (valueRange == 0) valueRange = 1; // Avoid division by zero

        var chartWidth = canvasWidth - 40;
        var chartHeight = canvasHeight - 40;
        var stepX = chartWidth / Math.Max(1, TrendData.Count - 1);

        // Couleur de la ligne
        var lineColor = (Color)ColorConverter.ConvertFromString("#D9A299");
        var areaColor = Color.FromArgb(60, lineColor.R, lineColor.G, lineColor.B);

        // Créer les points de la ligne
        var points = new PointCollection();
        var areaPoints = new PointCollection();

        // Point de départ pour l'aire
        areaPoints.Add(new Point(20, canvasHeight - 20));

        for (int i = 0; i < TrendData.Count; i++)
        {
            var trend = TrendData[i];
            var x = 20 + i * stepX;
            var y = canvasHeight - 20 - ((double)(trend.Value - minValue) / (double)valueRange * chartHeight);

            points.Add(new Point(x, y));
            areaPoints.Add(new Point(x, y));

            // Ajouter un point de données
            var dataPoint = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = new SolidColorBrush(lineColor),
                Stroke = Brushes.White,
                StrokeThickness = 2
            };

            Canvas.SetLeft(dataPoint, x - 4);
            Canvas.SetTop(dataPoint, y - 4);
            LineChartCanvas.Children.Add(dataPoint);

            // Ajouter une info-bulle au survol
            var tooltip = new ToolTip
            {
                Content = $"{trend.Label}\nValeur: {trend.Value:C}"
            };
            dataPoint.ToolTip = tooltip;

            // Effet d'animation au survol
            dataPoint.MouseEnter += (s, e) =>
            {
                dataPoint.Width = 12;
                dataPoint.Height = 12;
                Canvas.SetLeft(dataPoint, x - 6);
                Canvas.SetTop(dataPoint, y - 6);
            };

            dataPoint.MouseLeave += (s, e) =>
            {
                dataPoint.Width = 8;
                dataPoint.Height = 8;
                Canvas.SetLeft(dataPoint, x - 4);
                Canvas.SetTop(dataPoint, y - 4);
            };
        }

        // Point de fin pour l'aire
        areaPoints.Add(new Point(20 + (TrendData.Count - 1) * stepX, canvasHeight - 20));

        // Créer l'aire sous la courbe
        var areaPath = new Polygon
        {
            Points = areaPoints,
            Fill = new SolidColorBrush(areaColor),
            Stroke = null
        };
        LineChartCanvas.Children.Insert(0, areaPath);

        // Créer la ligne principale
        var mainLine = new Polyline
        {
            Points = points,
            Stroke = new SolidColorBrush(lineColor),
            StrokeThickness = 3,
            StrokeLineJoin = PenLineJoin.Round
        };
        LineChartCanvas.Children.Add(mainLine);

        // Ajouter les lignes de grille horizontales
        for (int i = 0; i <= 5; i++)
        {
            var gridY = canvasHeight - 20 - (i * chartHeight / 5);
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

            LineChartCanvas.Children.Insert(0, gridLine);

            // Label de valeur sur l'axe Y
            var gridValue = minValue + (valueRange * i / 5);
            var gridLabel = new TextBlock
            {
                Text = $"{gridValue:C0}",
                FontSize = 9,
                Foreground = Brushes.Gray,
                VerticalAlignment = VerticalAlignment.Center
            };

            Canvas.SetLeft(gridLabel, 2);
            Canvas.SetTop(gridLabel, gridY - 6);
            LineChartCanvas.Children.Add(gridLabel);
        }

        // Ajouter les lignes de grille verticales
        for (int i = 0; i < TrendData.Count; i++)
        {
            var gridX = 20 + i * stepX;
            var gridLine = new Line
            {
                X1 = gridX,
                Y1 = 20,
                X2 = gridX,
                Y2 = canvasHeight - 15,
                Stroke = Brushes.LightGray,
                StrokeThickness = 0.5,
                Opacity = 0.3
            };

            LineChartCanvas.Children.Insert(0, gridLine);
        }
    }

    #endregion
}