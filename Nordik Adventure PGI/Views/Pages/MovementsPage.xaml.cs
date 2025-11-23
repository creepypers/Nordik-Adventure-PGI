using System.Windows.Controls;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Views.Pages;

public partial class MovementsPage : UserControl
{
    public MovementsPageViewModel ViewModel { get; private set; }

    public MovementsPage()
    {
        InitializeComponent();
        ViewModel = new MovementsPageViewModel();
        DataContext = ViewModel;
    }
}
