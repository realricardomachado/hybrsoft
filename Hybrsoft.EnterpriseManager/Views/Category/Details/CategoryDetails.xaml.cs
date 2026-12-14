using Hybrsoft.UI.Windows.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Hybrsoft.EnterpriseManager.Views
{
	public sealed partial class CategoryDetails : UserControl
	{
		public CategoryDetails()
		{
			InitializeComponent();
		}

		public CategoryDetailsViewModel ViewModel
		{
			get => (CategoryDetailsViewModel)GetValue(ViewModelProperty);
			set => SetValue(ViewModelProperty, value);
		}

		public static readonly DependencyProperty ViewModelProperty =
			DependencyProperty.Register(
				nameof(ViewModel),
				typeof(CategoryDetailsViewModel),
				typeof(CategoryDetails),
				new PropertyMetadata(null));

		public void SetFocus()
		{
			details.SetFocus();
		}
	}
}
