using SistemaAPP.ViewModels;

namespace SistemaAPP.Views;

public partial class EarningsPage : ContentPage
{
    public EarningsPage(EarningsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
