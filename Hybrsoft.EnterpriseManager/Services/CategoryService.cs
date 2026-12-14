using Hybrsoft.UI.Windows.Models;
using Hybrsoft.UI.Windows.Services;
using Hybrsoft.EnterpriseManager.Services.DataServiceFactory;
using Hybrsoft.EnterpriseManager.Services.VirtualCollections;
using Hybrsoft.Infrastructure.Common;
using Hybrsoft.Infrastructure.DataServices;
using Hybrsoft.Infrastructure.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Hybrsoft.EnterpriseManager.Services
{
	public class CategoryService(IDataServiceFactory dataServiceFactory, ILogService logService) : ICategoryService
	{
		private readonly IDataServiceFactory _dataServiceFactory = dataServiceFactory;
		private readonly ILogService _logService = logService;

		public async Task<CategoryModel> GetCategoryAsync(long id)
		{
			using var dataService = _dataServiceFactory.CreateDataService();
			return await GetCategoryAsync(dataService, id);
		}

		private static async Task<CategoryModel> GetCategoryAsync(IDataService dataService, long id)
		{
			var item = await dataService.GetCategoryAsync(id);
			return item == null ? null : await CreateCategoryModelAsync(item);
		}

		public async Task<IList<CategoryModel>> GetCategoriesAsync(DataRequest<Category> request)
		{
			var collection = new CategoryCollection(this, _logService);
			await collection.LoadAsync(request);
			return collection;
		}

		public async Task<IList<CategoryModel>> GetCategoriesAsync(int skip, int take, DataRequest<Category> request)
		{
			var models = new List<CategoryModel>();
			using var dataService = _dataServiceFactory.CreateDataService();
			var items = await dataService.GetCategoriesAsync(skip, take, request);
			foreach (var item in items)
			{
				models.Add(await CreateCategoryModelAsync(item));
			}
			return models;
		}

		public async Task<int> GetCategoriesCountAsync(DataRequest<Category> request)
		{
			using var dataService = _dataServiceFactory.CreateDataService();
			return await dataService.GetCategoriesCountAsync(request);
		}

		public async Task<int> UpdateCategoryAsync(CategoryModel model)
		{
			using var dataService = _dataServiceFactory.CreateDataService();
			var item = model.CategoryID > 0
				? await dataService.GetCategoryAsync(model.CategoryID)
				: new Category();

			if (item != null)
			{
				item.Name = model.Name;
				item.Description = model.Description;
				await dataService.UpdateCategoryAsync(item);
				model.Merge(await GetCategoryAsync(dataService, item.CategoryID));
			}
			return 0;
		}

		public async Task<int> DeleteCategoryAsync(CategoryModel model)
		{
			using var dataService = _dataServiceFactory.CreateDataService();
			return await dataService.DeleteCategoriesAsync(new Category { CategoryID = model.CategoryID });
		}

		public async Task<int> DeleteCategoryRangeAsync(int index, int length, DataRequest<Category> request)
		{
			using var dataService = _dataServiceFactory.CreateDataService();
			var items = await dataService.GetCategoryKeysAsync(index, length, request);
			return await dataService.DeleteCategoriesAsync([.. items]);
		}

		private static async Task<CategoryModel> CreateCategoryModelAsync(Category source)
		{
			await Task.CompletedTask;
			return new CategoryModel
			{
				CategoryID = source.CategoryID,
				Name = source.Name,
				Description = source.Description,
				CreatedOn = source.CreatedOn,
				LastModifiedOn = source.LastModifiedOn
			};
		}
	}
}
