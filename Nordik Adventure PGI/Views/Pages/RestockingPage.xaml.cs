using System.Windows.Controls;
using Nordik_Adventure_PGI.ViewModels;

namespace Nordik_Adventure_PGI.Views.Pages;

public partial class RestockingPage : UserControl
{
    public RestockingPage()
    {
        InitializeComponent();
        DataContext = new RestockingPageViewModel();
    }
}
