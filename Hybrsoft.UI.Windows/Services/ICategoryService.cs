using Hybrsoft.UI.Windows.Models;
using Hybrsoft.Infrastructure.Common;
using Hybrsoft.Infrastructure.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hybrsoft.UI.Windows.Services
{
	public interface ICategoryService
	{
		Task<CategoryModel> GetCategoryAsync(long id);
		Task<IList<CategoryModel>> GetCategoriesAsync(DataRequest<Category> request);
		Task<IList<CategoryModel>> GetCategoriesAsync(int skip, int take, DataRequest<Category> request);
		Task<int> GetCategoriesCountAsync(DataRequest<Category> request);
		Task<int> UpdateCategoryAsync(CategoryModel model);
		Task<int> DeleteCategoryAsync(CategoryModel model);
		Task<int> DeleteCategoryRangeAsync(int index, int length, DataRequest<Category> request);
	}
}
