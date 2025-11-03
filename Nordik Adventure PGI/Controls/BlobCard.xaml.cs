using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Nordik_Adventure_PGI.Controls
{
    /// <summary>
    /// Contrôle personnalisé BlobCard avec forme organique et dégradés
    /// </summary>
    public partial class BlobCard : UserControl
    {
        #region Dependency Properties

        /// <summary>
        /// Titre affiché sur la carte
        /// </summary>
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(nameof(Title), typeof(string), typeof(BlobCard), 
                new PropertyMetadata(string.Empty));

        /// <summary>
        /// Valeur principale affichée sur la carte
        /// </summary>
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(nameof(Value), typeof(object), typeof(BlobCard), 
                new PropertyMetadata(string.Empty));

        /// <summary>
        /// Icône affichée sur la carte (emoji ou caractère)
        /// </summary>
        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register(nameof(Icon), typeof(string), typeof(BlobCard), 
                new PropertyMetadata("📊"));

        /// <summary>
        /// Couleur de début du dégradé
        /// </summary>
        public static readonly DependencyProperty GradientStartProperty =
            DependencyProperty.Register(nameof(GradientStart), typeof(Color), typeof(BlobCard), 
                new PropertyMetadata(Color.FromRgb(0xFA, 0xF7, 0xF3), OnGradientChanged));

        /// <summary>
        /// Couleur de fin du dégradé
        /// </summary>
        public static readonly DependencyProperty GradientEndProperty =
            DependencyProperty.Register(nameof(GradientEnd), typeof(Color), typeof(BlobCard), 
                new PropertyMetadata(Color.FromRgb(0xDC, 0xC5, 0xB2), OnGradientChanged));

        /// <summary>
        /// Brush de dégradé calculé automatiquement
        /// </summary>
        public static readonly DependencyProperty GradientBrushProperty =
            DependencyProperty.Register(nameof(GradientBrush), typeof(Brush), typeof(BlobCard), 
                new PropertyMetadata(null));

        /// <summary>
        /// Largeur minimale de la carte
        /// </summary>
        public static readonly DependencyProperty CardMinWidthProperty =
            DependencyProperty.Register(nameof(CardMinWidth), typeof(double), typeof(BlobCard), 
                new PropertyMetadata(200.0));

        /// <summary>
        /// Largeur maximale de la carte
        /// </summary>
        public static readonly DependencyProperty CardMaxWidthProperty =
            DependencyProperty.Register(nameof(CardMaxWidth), typeof(double), typeof(BlobCard), 
                new PropertyMetadata(400.0));

        /// <summary>
        /// Hauteur minimale de la carte
        /// </summary>
        public static readonly DependencyProperty CardMinHeightProperty =
            DependencyProperty.Register(nameof(CardMinHeight), typeof(double), typeof(BlobCard), 
                new PropertyMetadata(100.0));

        /// <summary>
        /// Hauteur maximale de la carte
        /// </summary>
        public static readonly DependencyProperty CardMaxHeightProperty =
            DependencyProperty.Register(nameof(CardMaxHeight), typeof(double), typeof(BlobCard), 
                new PropertyMetadata(200.0));

        #endregion

        #region Properties

        /// <summary>
        /// Titre affiché sur la carte
        /// </summary>
        public string Title
        {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        /// <summary>
        /// Valeur principale affichée sur la carte
        /// </summary>
        public object Value
        {
            get => GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        /// <summary>
        /// Icône affichée sur la carte
        /// </summary>
        public string Icon
        {
            get => (string)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        /// <summary>
        /// Couleur de début du dégradé
        /// </summary>
        public Color GradientStart
        {
            get => (Color)GetValue(GradientStartProperty);
            set => SetValue(GradientStartProperty, value);
        }

        /// <summary>
        /// Couleur de fin du dégradé
        /// </summary>
        public Color GradientEnd
        {
            get => (Color)GetValue(GradientEndProperty);
            set => SetValue(GradientEndProperty, value);
        }

        /// <summary>
        /// Brush de dégradé calculé
        /// </summary>
        public Brush GradientBrush
        {
            get => (Brush)GetValue(GradientBrushProperty);
            private set => SetValue(GradientBrushProperty, value);
        }

        /// <summary>
        /// Largeur minimale de la carte
        /// </summary>
        public double CardMinWidth
        {
            get => (double)GetValue(CardMinWidthProperty);
            set => SetValue(CardMinWidthProperty, value);
        }

        /// <summary>
        /// Largeur maximale de la carte
        /// </summary>
        public double CardMaxWidth
        {
            get => (double)GetValue(CardMaxWidthProperty);
            set => SetValue(CardMaxWidthProperty, value);
        }

        /// <summary>
        /// Hauteur minimale de la carte
        /// </summary>
        public double CardMinHeight
        {
            get => (double)GetValue(CardMinHeightProperty);
            set => SetValue(CardMinHeightProperty, value);
        }

        /// <summary>
        /// Hauteur maximale de la carte
        /// </summary>
        public double CardMaxHeight
        {
            get => (double)GetValue(CardMaxHeightProperty);
            set => SetValue(CardMaxHeightProperty, value);
        }

        #endregion

        #region Constructor

        public BlobCard()
        {
            InitializeComponent();
            UpdateGradientBrush();
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Callback appelé quand les couleurs du dégradé changent
        /// </summary>
        private static void OnGradientChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is BlobCard card)
            {
                card.UpdateGradientBrush();
            }
        }

        /// <summary>
        /// Met à jour le brush de dégradé basé sur les couleurs définies
        /// </summary>
        private void UpdateGradientBrush()
        {
            var gradientBrush = new LinearGradientBrush
            {
                StartPoint = new Point(0, 0),
                EndPoint = new Point(1, 1)
            };

            gradientBrush.GradientStops.Add(new GradientStop(GradientStart, 0.0));
            gradientBrush.GradientStops.Add(new GradientStop(GradientEnd, 1.0));

            // Ajouter un point intermédiaire pour plus de douceur
            var midColor = Color.FromRgb(
                (byte)((GradientStart.R + GradientEnd.R) / 2),
                (byte)((GradientStart.G + GradientEnd.G) / 2),
                (byte)((GradientStart.B + GradientEnd.B) / 2)
            );
            gradientBrush.GradientStops.Add(new GradientStop(midColor, 0.5));

            GradientBrush = gradientBrush;
        }

        #endregion
    }
}