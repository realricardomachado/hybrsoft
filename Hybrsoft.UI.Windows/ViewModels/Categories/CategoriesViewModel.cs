using Hybrsoft.UI.Windows.Infrastructure.ViewModels;
using Hybrsoft.UI.Windows.Services;
using System.Threading.Tasks;

namespace Hybrsoft.UI.Windows.ViewModels
{
	public partial class CategoriesViewModel : ViewModelBase
	{
		public CategoriesViewModel(ICategoryService categoryService, ICommonServices commonServices)
			: base(commonServices)
		{
			_categoryService = categoryService;
			CategoryList = new CategoryListViewModel(_categoryService, commonServices);
		}

		private readonly ICategoryService _categoryService;

		public CategoryListViewModel CategoryList { get; set; }

		public async Task LoadAsync(CategoryListArgs args)
		{
			await CategoryList.LoadAsync(args);
		}

		public void Unload()
		{
			CategoryList.Unload();
		}

		public void Subscribe()
		{
			CategoryList.Subscribe();
		}

		public void Unsubscribe()
		{
			CategoryList.Unsubscribe();
		}
	}
}
