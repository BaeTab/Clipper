using System.Windows;
using Clipper.ViewModels;

namespace Clipper.Views;

public partial class QuickPasteWindow : Window
{
    public QuickPasteWindow(QuickPasteViewModel vm)
    {
        InitializeComponent();
        DataContext = vm;
    }
}
