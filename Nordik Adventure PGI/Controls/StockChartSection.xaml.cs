using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Nordik_Adventure_PGI.Models;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Controls;

/// <summary>
/// Section du graphique de répartition du stock par catégorie
/// </summary>
public partial class StockChartSection : UserControl
{
    #region Propriétés de dépendance

    /// <summary>
    /// Données des catégories de stock pour le graphique
    /// </summary>
    public static readonly DependencyProperty CategoryStockDataProperty =
        DependencyProperty.Register(
            nameof(CategoryStockData),
            typeof(ObservableCollection<CategoryStockViewModel>),
            typeof(StockChartSection),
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

    public StockChartSection()
    {
        InitializeComponent();
        InitializeChart();
    }

    #region Méthodes privées

    /// <summary>
    /// Initialise le graphique avec des données vides
    /// </summary>
    private void InitializeChart()
    {
        CategoryStockData = new ObservableCollection<CategoryStockViewModel>();
        Loaded += StockChartSection_Loaded;
    }

    private void StockChartSection_Loaded(object sender, RoutedEventArgs e)
    {
        UpdateChart();
    }

    /// <summary>
    /// Gestionnaire d'événement pour les changements de données de catégorie
    /// </summary>
    private static void OnCategoryStockDataChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is StockChartSection control)
        {
            control.UpdateChart();
        }
    }

    /// <summary>
    /// Met à jour le graphique avec les nouvelles données
    /// </summary>
    private void UpdateChart()
    {
        ChartCanvas.Children.Clear();

        if (CategoryStockData == null || !CategoryStockData.Any())
            return;

        var canvasWidth = ChartCanvas.Width > 0 ? ChartCanvas.Width : 300;
        var canvasHeight = ChartCanvas.Height > 0 ? ChartCanvas.Height : 300;
        
        var radius = Math.Min(canvasWidth, canvasHeight) / 2 - 20;
        var centerX = canvasWidth / 2;
        var centerY = canvasHeight / 2;

        double currentAngle = 0;
        var totalValue = CategoryStockData.Sum(c => (double)c.TotalValue);

        for (int i = 0; i < CategoryStockData.Count; i++)
        {
            var category = CategoryStockData[i];
            var colorIndex = i % NordikColors.Length;
            var color = (Color)ColorConverter.ConvertFromString(NordikColors[colorIndex]);

            // Assigner la couleur au ViewModel pour la légende
            category.CategoryColor = new SolidColorBrush(color);

            // Calculer l'angle pour cette tranche
            var sweepAngle = (double)category.TotalValue / totalValue * 360;

            // Créer la tranche du graphique circulaire
            var pieSlice = CreatePieSlice(centerX, centerY, radius, currentAngle, sweepAngle, color);
            ChartCanvas.Children.Add(pieSlice);

            // Ajouter le label de pourcentage
            var labelAngle = currentAngle + sweepAngle / 2;
            var labelRadius = radius * 0.7;
            var labelX = centerX + labelRadius * Math.Cos(labelAngle * Math.PI / 180);
            var labelY = centerY + labelRadius * Math.Sin(labelAngle * Math.PI / 180);

            var label = new TextBlock
            {
                Text = $"{category.Percentage:F1}%",
                Foreground = Brushes.White,
                FontWeight = FontWeights.Bold,
                FontSize = 12,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            Canvas.SetLeft(label, labelX - 15);
            Canvas.SetTop(label, labelY - 8);
            ChartCanvas.Children.Add(label);

            currentAngle += sweepAngle;
        }
    }

    /// <summary>
    /// Crée une tranche de graphique circulaire
    /// </summary>
    private Path CreatePieSlice(double centerX, double centerY, double radius, double startAngle, double sweepAngle, Color color)
    {
        var startAngleRad = startAngle * Math.PI / 180;
        var endAngleRad = (startAngle + sweepAngle) * Math.PI / 180;

        var startX = centerX + radius * Math.Cos(startAngleRad);
        var startY = centerY + radius * Math.Sin(startAngleRad);
        var endX = centerX + radius * Math.Cos(endAngleRad);
        var endY = centerY + radius * Math.Sin(endAngleRad);

        var geometry = new PathGeometry();
        var figure = new PathFigure { StartPoint = new Point(centerX, centerY) };

        figure.Segments.Add(new LineSegment(new Point(startX, startY), true));
        figure.Segments.Add(new ArcSegment(
            new Point(endX, endY),
            new Size(radius, radius),
            0,
            sweepAngle > 180,
            SweepDirection.Clockwise,
            true));
        figure.Segments.Add(new LineSegment(new Point(centerX, centerY), true));

        geometry.Figures.Add(figure);

        var path = new Path
        {
            Data = geometry,
            Fill = new SolidColorBrush(color),
            Stroke = Brushes.White,
            StrokeThickness = 2
        };

        return path;
    }

    #endregion
}

