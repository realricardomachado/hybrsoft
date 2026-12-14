using Hybrsoft.Enums;
using Hybrsoft.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Hybrsoft.UI.Windows.ViewModels
{
	public class CategoryListArgs
	{
		public static CategoryListArgs CreateEmpty() => new() { IsEmpty = true };

		public CategoryListArgs()
		{
			OrderBys = [(category => category.Name, OrderBy.Asc)];
		}

		public bool IsEmpty { get; set; }
		public string Query { get; set; }
		public List<(Expression<Func<Category, object>> KeySelector, OrderBy OrderBy)> OrderBys { get; set; }
	}
}
