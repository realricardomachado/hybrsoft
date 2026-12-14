using Hybrsoft.UI.Windows.Models;
using Hybrsoft.UI.Windows.Services;
using Hybrsoft.EnterpriseManager.Common.VirtualCollection;
using Hybrsoft.Infrastructure.Common;
using Hybrsoft.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hybrsoft.EnterpriseManager.Services.VirtualCollections
{
	public partial class CategoryCollection(ICategoryService categoryService, ILogService logService)
		: VirtualCollection<CategoryModel>(logService)
	{
		private DataRequest<Category> _dataRequest;

		public ICategoryService CategoryService { get; } = categoryService;

		private readonly CategoryModel _defaultItem = CategoryModel.CreateEmpty();
		protected override CategoryModel DefaultItem => _defaultItem;

		public async Task LoadAsync(DataRequest<Category> dataRequest)
		{
			try
			{
				_dataRequest = dataRequest;
				Count = await CategoryService.GetCategoriesCountAsync(_dataRequest);
				Ranges[0] = await CategoryService.GetCategoriesAsync(0, RangeSize, _dataRequest);
			}
			catch (Exception)
			{
				Count = 0;
				throw;
			}
		}

		protected override async Task<IList<CategoryModel>> FetchDataAsync(int rangeIndex, int rangeSize)
		{
			try
			{
				return await CategoryService.GetCategoriesAsync(
					rangeIndex * rangeSize,
					rangeSize,
					_dataRequest);
			}
			catch (Exception ex)
			{
				LogException("CategoryCollection", "Fetch", ex);
			}
			return null;
		}
	}
}
