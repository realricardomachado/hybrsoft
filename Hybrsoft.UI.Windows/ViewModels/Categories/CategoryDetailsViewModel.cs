using Hybrsoft.UI.Windows.Models;
using Hybrsoft.UI.Windows.Infrastructure.Common;
using Hybrsoft.UI.Windows.Services;
using Hybrsoft.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hybrsoft.UI.Windows.ViewModels
{
	public partial class CategoryDetailsViewModel(ICategoryService categoryService,
		ICommonServices commonServices) : GenericDetailsViewModel<CategoryModel>(commonServices)
	{
		private readonly ICategoryService _categoryService = categoryService;

		public override string Title => ItemIsNew
			? ResourceService.GetString<CategoryDetailsViewModel>(ResourceFiles.UI, "TitleNew")
			: Item.Name;

		public override bool ItemIsNew => Item?.IsNew ?? true;

		public CategoryDetailsArgs ViewModelArgs { get; private set; }

		public async Task LoadAsync(CategoryDetailsArgs args)
		{
			ViewModelArgs = args ?? CategoryDetailsArgs.CreateDefault();

			if (ViewModelArgs.IsNew)
			{
				Item = new CategoryModel();
				IsEditMode = true;
			}
			else
			{
				try
				{
					var item = await _categoryService.GetCategoryAsync(ViewModelArgs.CategoryID);
					Item = item ?? new CategoryModel
					{
						CategoryID = ViewModelArgs.CategoryID,
						IsEmpty = true
					};
				}
				catch (Exception ex)
				{
					LogException("Category", "Load", ex);
				}
			}

			NotifyPropertyChanged(nameof(ItemIsNew));
		}

		public void Unload()
		{
			ViewModelArgs.CategoryID = Item?.CategoryID ?? 0;
		}

		public void Subscribe()
		{
			MessageService.Subscribe<CategoryDetailsViewModel, CategoryModel>(this, OnDetailsMessage);
			MessageService.Subscribe<CategoryListViewModel>(this, OnListMessage);
		}

		public void Unsubscribe()
		{
			MessageService.Unsubscribe(this);
		}

		protected override async Task<bool> SaveItemAsync(CategoryModel model)
		{
			try
			{
				string startTitle = ResourceService.GetString(ResourceFiles.InfoMessages, "Processing");
				string startMessage = ResourceService.GetString<CategoryDetailsViewModel>(
					ResourceFiles.InfoMessages, "SavingCategory");
				StartStatusMessage(startTitle, startMessage);
				await Task.Delay(100);
				await _categoryService.UpdateCategoryAsync(model);
				string endTitle = ResourceService.GetString(ResourceFiles.InfoMessages, "SaveSuccessful");
				string endMessage = ResourceService.GetString<CategoryDetailsViewModel>(
					ResourceFiles.InfoMessages, "CategorySaved");
				EndStatusMessage(endTitle, endMessage, LogType.Success);
				LogSuccess("Category", "Save", "Category saved successfully",
					$"Category {model.CategoryID} '{model.Name}' was saved successfully.");
				return true;
			}
			catch (Exception ex)
			{
				string title = ResourceService.GetString(ResourceFiles.Errors, "SaveFailed");
				string message = ResourceService.GetString<CategoryDetailsViewModel>(
					ResourceFiles.Errors, "ErrorSavingCategory0");
				StatusError(title, string.Format(message, ex.Message));
				LogException("Category", "Save", ex);
				return false;
			}
		}

		protected override async Task<bool> DeleteItemAsync(CategoryModel model)
		{
			try
			{
				string startTitle = ResourceService.GetString(ResourceFiles.InfoMessages, "Processing");
				string startMessage = ResourceService.GetString<CategoryDetailsViewModel>(
					ResourceFiles.InfoMessages, "DeletingCategory");
				StartStatusMessage(startTitle, startMessage);
				await Task.Delay(100);
				await _categoryService.DeleteCategoryAsync(model);
				string endTitle = ResourceService.GetString(ResourceFiles.InfoMessages, "DeletionSuccessful");
				string endMessage = ResourceService.GetString<CategoryDetailsViewModel>(
					ResourceFiles.InfoMessages, "CategoryDeleted");
				EndStatusMessage(endTitle, endMessage, LogType.Warning);
				LogWarning("Category", "Delete", "Category deleted",
					$"Category {model.CategoryID} '{model.Name}' was deleted.");
				return true;
			}
			catch (Exception ex)
			{
				string title = ResourceService.GetString(ResourceFiles.Errors, "DeletionFailed");
				string message = ResourceService.GetString<CategoryDetailsViewModel>(
					ResourceFiles.Errors, "ErrorDeletingCategory0");
				StatusError(title, string.Format(message, ex.Message));
				LogException("Category", "Delete", ex);
				return false;
			}
		}

		protected override async Task<bool> ConfirmDeleteAsync()
		{
			string title = ResourceService.GetString(ResourceFiles.UI, "ContentDialog_Title_ConfirmDelete");
			string content = ResourceService.GetString<CategoryDetailsViewModel>(
				ResourceFiles.Questions, "AreYouSureYouWantToDeleteCurrentCategory");
			string delete = ResourceService.GetString(ResourceFiles.UI, "ContentDialog_PrimaryButtonText_Delete");
			string cancel = ResourceService.GetString(ResourceFiles.UI, "ContentDialog_CloseButtonText_Cancel");
			return await DialogService.ShowAsync(title, content, delete, cancel);
		}

		protected override IEnumerable<IValidationConstraint<CategoryModel>> GetValidationConstraints(CategoryModel model)
		{
			string propertyName = ResourceService.GetString<GenericDetailsViewModel<CategoryModel>>(
				ResourceFiles.ValidationErrors, "PropertyName");
			var requiredName = new RequiredConstraint<CategoryModel>(propertyName, category => category.Name);
			requiredName.SetResourceService(ResourceService);
			yield return requiredName;
		}

		#region Handle external messages
		private async void OnDetailsMessage(
			CategoryDetailsViewModel sender,
			string message,
			CategoryModel changed)
		{
			var current = Item;
			if (current != null && changed != null && changed.CategoryID == current.CategoryID)
			{
				if (message == "ItemChanged")
				{
					await ContextService.RunAsync(async () =>
					{
						try
						{
							var item = await _categoryService.GetCategoryAsync(current.CategoryID);
							item ??= new CategoryModel
							{
								CategoryID = current.CategoryID,
								IsEmpty = true
							};
							current.Merge(item);
							current.NotifyChanges();
							NotifyPropertyChanged(nameof(Title));
							if (IsEditMode)
							{
								string title = ResourceService.GetString(ResourceFiles.Warnings, "ExternalModification");
								string warning = ResourceService.GetString<CategoryDetailsViewModel>(
									ResourceFiles.Warnings, "ThisCategoryHasBeenModifiedExternally");
								WarningMessage(title, warning);
							}
						}
						catch (Exception ex)
						{
							LogException("Category", "Handle Changes", ex);
						}
					});
				}
				else if (message == "ItemDeleted")
				{
					await OnItemDeletedExternally();
				}
			}
		}

		private async void OnListMessage(CategoryListViewModel sender, string message, object args)
		{
			var current = Item;
			if (current != null)
			{
				if (message == "ItemsDeleted" &&
					args is IList<CategoryModel> deletedModels &&
					deletedModels.Any(category => category.CategoryID == current.CategoryID))
				{
					await OnItemDeletedExternally();
				}
				else if (message == "ItemRangesDeleted")
				{
					try
					{
						var category = await _categoryService.GetCategoryAsync(current.CategoryID);
						if (category == null)
						{
							await OnItemDeletedExternally();
						}
					}
					catch (Exception ex)
					{
						LogException("Category", "Handle Ranges Deleted", ex);
					}
				}
			}
		}

		private async Task OnItemDeletedExternally()
		{
			await ContextService.RunAsync(() =>
			{
				CancelEdit();
				IsEnabled = false;
				string title = ResourceService.GetString(ResourceFiles.Warnings, "ExternalDeletion");
				string message = ResourceService.GetString<CategoryDetailsViewModel>(
					ResourceFiles.Warnings, "ThisCategoryHasBeenDeletedExternally");
				WarningMessage(title, message);
			});
		}
		#endregion
	}
}
