using System.Windows;
using System.Windows.Controls;

namespace Nordik_Adventure_PGI.Controls
{
    /// <summary>
    /// Logique d'interaction pour HeaderSection.xaml
    /// Barre supérieure avec logo, recherche et profil utilisateur
    /// </summary>
    public partial class HeaderSection : UserControl
    {
        public HeaderSection()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Propriété de dépendance pour le texte de recherche
        /// </summary>
        public static readonly DependencyProperty SearchTextProperty =
            DependencyProperty.Register(
                nameof(SearchText),
                typeof(string),
                typeof(HeaderSection),
                new PropertyMetadata(string.Empty, OnSearchTextChanged));

        /// <summary>
        /// Texte de recherche saisi par l'utilisateur
        /// </summary>
        public string SearchText
        {
            get => (string)GetValue(SearchTextProperty);
            set => SetValue(SearchTextProperty, value);
        }

        /// <summary>
        /// Propriété de dépendance pour le nom d'utilisateur
        /// </summary>
        public static readonly DependencyProperty UserNameProperty =
            DependencyProperty.Register(
                nameof(UserName),
                typeof(string),
                typeof(HeaderSection),
                new PropertyMetadata("Admin"));

        /// <summary>
        /// Nom de l'utilisateur connecté
        /// </summary>
        public string UserName
        {
            get => (string)GetValue(UserNameProperty);
            set => SetValue(UserNameProperty, value);
        }

        /// <summary>
        /// Propriété de dépendance pour le rôle utilisateur
        /// </summary>
        public static readonly DependencyProperty UserRoleProperty =
            DependencyProperty.Register(
                nameof(UserRole),
                typeof(string),
                typeof(HeaderSection),
                new PropertyMetadata("Gestionnaire"));

        /// <summary>
        /// Rôle de l'utilisateur connecté
        /// </summary>
        public string UserRole
        {
            get => (string)GetValue(UserRoleProperty);
            set => SetValue(UserRoleProperty, value);
        }

        /// <summary>
        /// Événement déclenché lors du changement du texte de recherche
        /// </summary>
        public static readonly RoutedEvent SearchTextChangedEvent =
            EventManager.RegisterRoutedEvent(
                nameof(SearchTextChanged),
                RoutingStrategy.Bubble,
                typeof(RoutedEventHandler),
                typeof(HeaderSection));

        /// <summary>
        /// Événement public pour le changement de texte de recherche
        /// </summary>
        public event RoutedEventHandler SearchTextChanged
        {
            add => AddHandler(SearchTextChangedEvent, value);
            remove => RemoveHandler(SearchTextChangedEvent, value);
        }

        /// <summary>
        /// Gestionnaire du changement de texte de recherche
        /// </summary>
        private static void OnSearchTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is HeaderSection headerSection)
            {
                var args = new RoutedEventArgs(SearchTextChangedEvent);
                headerSection.RaiseEvent(args);
            }
        }
    }
}