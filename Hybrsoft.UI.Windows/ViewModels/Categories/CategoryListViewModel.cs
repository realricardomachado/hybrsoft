using Hybrsoft.Enums;
using Hybrsoft.Infrastructure.Common;
using Hybrsoft.Infrastructure.Models;
using Hybrsoft.UI.Windows.Infrastructure.Common;
using Hybrsoft.UI.Windows.Infrastructure.ViewModels;
using Hybrsoft.UI.Windows.Models;
using Hybrsoft.UI.Windows.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Hybrsoft.UI.Windows.ViewModels
{
	public partial class CategoryListViewModel(ICategoryService categoryService,
		ICommonServices commonServices) : GenericListViewModel<CategoryModel>(commonServices)
	{
		private readonly ICategoryService _categoryService = categoryService;

		private string StartTitle => ResourceService.GetString(ResourceFiles.InfoMessages, "Processing");
		private string StartMessage => ResourceService.GetString<CategoryListViewModel>(
			ResourceFiles.InfoMessages, "LoadingCategories");
		private string EndTitle => ResourceService.GetString(ResourceFiles.InfoMessages, "LoadSuccessful");
		private string EndMessage => ResourceService.GetString<CategoryListViewModel>(
			ResourceFiles.InfoMessages, "CategoriesLoaded");
		public string Prefix => ResourceService.GetString<CategoryListViewModel>(
			ResourceFiles.UI, "Prefix");

		public CategoryListArgs ViewModelArgs { get; private set; }

		public async Task LoadAsync(CategoryListArgs args)
		{
			ViewModelArgs = args ?? CategoryListArgs.CreateEmpty();
			Query = ViewModelArgs.Query;
			await RefreshWithStatusAsync();
		}

		public void Unload()
		{
			ViewModelArgs.Query = Query;
			(Items as IDisposable)?.Dispose();
			Items = null;
			SelectedItems = null;
			SelectedIndexRanges = null;
		}

		public void Subscribe()
		{
			MessageService.Subscribe<CategoryListViewModel>(this, OnMessage);
		}

		public void Unsubscribe()
		{
			MessageService.Unsubscribe(this);
		}

		public CategoryListArgs CreateArgs()
		{
			return new CategoryListArgs
			{
				Query = Query,
				OrderBys = ViewModelArgs.OrderBys
			};
		}

		public async Task<bool> RefreshAsync()
		{
			bool isOk = true;
			Items = null;
			ItemsCount = 0;
			SelectedItem = null;

			try
			{
				Items = await GetItemsAsync();
			}
			catch (Exception ex)
			{
				Items = [];
				string title = ResourceService.GetString(ResourceFiles.Errors, "LoadFailed");
				string message = ResourceService.GetString<CategoryListViewModel>(
					ResourceFiles.Errors, "ErrorLoadingCategories0");
				StatusError(title, string.Format(message, ex.Message));
				LogException("Categories", "Refresh", ex);
				isOk = false;
			}

			ItemsCount = Items.Count;
			if (!IsMultipleSelection)
			{
				SelectedItem = Items.FirstOrDefault();
			}
			NotifyPropertyChanged(nameof(Title));
			return isOk;
		}

		private async Task<IList<CategoryModel>> GetItemsAsync()
		{
			if (!ViewModelArgs.IsEmpty)
			{
				return await _categoryService.GetCategoriesAsync(BuildDataRequest());
			}
			return [];
		}

		public ICommand OpenInNewViewCommand => new RelayCommand(OnOpenInNewView);

		private async void OnOpenInNewView()
		{
			if (SelectedItem != null)
			{
				await NavigationService.CreateNewViewAsync<CategoryDetailsViewModel>(
					new CategoryDetailsArgs { CategoryID = SelectedItem.CategoryID });
			}
		}

		protected override async void OnNew()
		{
			if (IsMainView)
			{
				await NavigationService.CreateNewViewAsync<CategoryDetailsViewModel>(
					new CategoryDetailsArgs());
			}
			else
			{
				NavigationService.Navigate<CategoryDetailsViewModel>(new CategoryDetailsArgs());
			}
			StatusReady();
		}

		protected override async void OnRefresh()
		{
			await RefreshWithStatusAsync();
		}

		private async Task<bool> RefreshWithStatusAsync()
		{
			StartStatusMessage(StartTitle, StartMessage);
			bool isOk = await RefreshAsync();
			if (isOk)
			{
				EndStatusMessage(EndTitle, EndMessage);
			}
			return isOk;
		}

		protected override async void OnDeleteSelection()
		{
			StatusReady();
			string dialogTitle = ResourceService.GetString(ResourceFiles.UI, "ContentDialog_Title_ConfirmDelete");
			string content = ResourceService.GetString<CategoryListViewModel>(
				ResourceFiles.Questions, "AreYouSureYouWantToDeleteSelectedCategories");
			string delete = ResourceService.GetString(ResourceFiles.UI, "ContentDialog_PrimaryButtonText_Delete");
			string cancel = ResourceService.GetString(ResourceFiles.UI, "ContentDialog_CloseButtonText_Cancel");

			if (await DialogService.ShowAsync(dialogTitle, content, delete, cancel))
			{
				bool success = false;
				int count = 0;
				try
				{
					string message = ResourceService.GetString<CategoryListViewModel>(
						ResourceFiles.InfoMessages, "Deleting0Categories");
					if (SelectedIndexRanges != null)
					{
						count = SelectedIndexRanges.Sum(range => range.Length);
						StartStatusMessage(StartTitle, string.Format(message, count));
						success = await DeleteRangesAsync(SelectedIndexRanges);
						if (success)
						{
							MessageService.Send(this, "ItemRangesDeleted", SelectedIndexRanges);
						}
					}
					else if (SelectedItems != null)
					{
						count = SelectedItems.Count;
						StartStatusMessage(StartTitle, string.Format(message, count));
						await DeleteItemsAsync(SelectedItems);
						MessageService.Send(this, "ItemsDeleted", SelectedItems);
						success = true;
					}
				}
				catch (Exception ex)
				{
					string title = ResourceService.GetString(ResourceFiles.Errors, "DeletionFailed");
					string message = ResourceService.GetString<CategoryListViewModel>(
						ResourceFiles.Errors, "ErrorDeleting0Categories1");
					StatusError(title, string.Format(message, count, ex.Message));
					LogException("Categories", "Delete", ex);
					count = 0;
				}

				if (success)
				{
					await RefreshAsync();
					SelectedIndexRanges = null;
					SelectedItems = null;
					if (count > 0)
					{
						string title = ResourceService.GetString(ResourceFiles.InfoMessages, "DeletionSuccessful");
						string message = ResourceService.GetString<CategoryListViewModel>(
							ResourceFiles.InfoMessages, "0CategoriesDeleted");
						EndStatusMessage(title, string.Format(message, count), LogType.Warning);
					}
				}
				else
				{
					string title = ResourceService.GetString(ResourceFiles.Errors, "DeletionFailed");
					string message = ResourceService.GetString(ResourceFiles.Errors, "DeleteNotAllowed");
					StatusError(title, message);
				}
			}
		}

		private async Task DeleteItemsAsync(IEnumerable<CategoryModel> models)
		{
			foreach (var model in models)
			{
				await _categoryService.DeleteCategoryAsync(model);
				LogWarning(model);
			}
		}

		private async Task<bool> DeleteRangesAsync(IEnumerable<IndexRange> ranges)
		{
			DataRequest<Category> request = BuildDataRequest();
			List<CategoryModel> models = [];

			foreach (var range in ranges)
			{
				var items = await _categoryService.GetCategoriesAsync(
					range.Index,
					range.Length,
					request);
				models.AddRange(items);
			}

			foreach (var range in ranges.Reverse())
			{
				await _categoryService.DeleteCategoryRangeAsync(
					range.Index,
					range.Length,
					request);
			}

			foreach (var model in models)
			{
				LogWarning(model);
			}
			return true;
		}

		private DataRequest<Category> BuildDataRequest()
		{
			return new DataRequest<Category>
			{
				Query = Query,
				OrderBys = ViewModelArgs.OrderBys
			};
		}

		private void LogWarning(CategoryModel model)
		{
			LogWarning("Category", "Delete", "Category deleted",
				$"Category {model.CategoryID} '{model.Name}' was deleted.");
		}

		private async void OnMessage(ViewModelBase sender, string message, object args)
		{
			if (message is "NewItemSaved" or "ItemDeleted" or "ItemsDeleted" or "ItemRangesDeleted")
			{
				await ContextService.RunAsync(async () =>
				{
					await RefreshAsync();
				});
			}
		}
	}
}
