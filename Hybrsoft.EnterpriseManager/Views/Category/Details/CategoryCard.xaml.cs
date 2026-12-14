using Hybrsoft.UI.Windows.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Hybrsoft.EnterpriseManager.Views
{
	public sealed partial class CategoryCard : UserControl
	{
		public CategoryCard()
		{
			InitializeComponent();
		}

		public CategoryModel Item
		{
			get => (CategoryModel)GetValue(ItemProperty);
			set => SetValue(ItemProperty, value);
		}

		public static readonly DependencyProperty ItemProperty =
			DependencyProperty.Register(
				nameof(Item),
				typeof(CategoryModel),
				typeof(CategoryCard),
				new PropertyMetadata(null));
	}
}
