using Hybrsoft.UI.Windows.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Hybrsoft.EnterpriseManager.Views
{
	public sealed partial class CategoryList : UserControl
	{
		public CategoryList()
		{
			InitializeComponent();
		}

		public CategoryListViewModel ViewModel
		{
			get => (CategoryListViewModel)GetValue(ViewModelProperty);
			set => SetValue(ViewModelProperty, value);
		}

		public static readonly DependencyProperty ViewModelProperty =
			DependencyProperty.Register(
				nameof(ViewModel),
				typeof(CategoryListViewModel),
				typeof(CategoryList),
				new PropertyMetadata(null));
	}
}
