using Hybrsoft.UI.Windows.Infrastructure.ViewModels;
using System;

namespace Hybrsoft.UI.Windows.Models
{
	public partial class CategoryModel : ObservableObject
	{
		public static CategoryModel CreateEmpty() => new() { CategoryID = -1, IsEmpty = true };

		public long CategoryID { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public DateTimeOffset CreatedOn { get; set; }
		public DateTimeOffset? LastModifiedOn { get; set; }

		public bool IsNew => CategoryID <= 0;

		public override void Merge(ObservableObject source)
		{
			if (source is CategoryModel model)
			{
				Merge(model);
			}
		}

		public void Merge(CategoryModel source)
		{
			if (source != null)
			{
				CategoryID = source.CategoryID;
				Name = source.Name;
				Description = source.Description;
				CreatedOn = source.CreatedOn;
				LastModifiedOn = source.LastModifiedOn;
			}
		}
	}
}
