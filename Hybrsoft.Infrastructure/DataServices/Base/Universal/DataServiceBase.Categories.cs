using Hybrsoft.Enums;
using Hybrsoft.Infrastructure.Common;
using Hybrsoft.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Hybrsoft.Infrastructure.DataServices.Base
{
	partial class DataServiceBase
	{
		public async Task<Category> GetCategoryAsync(long id)
		{
			return await _universalDataSource.Categories
				.Where(category => category.CategoryID == id)
				.AsNoTracking()
				.FirstOrDefaultAsync();
		}

		public async Task<IList<Category>> GetCategoriesAsync(int skip, int take, DataRequest<Category> request)
		{
			IQueryable<Category> items = GetCategories(request);

			return await items.Skip(skip).Take(take)
				.Select(category => new Category
				{
					CategoryID = category.CategoryID,
					Name = category.Name,
					Description = category.Description
				})
				.AsNoTracking()
				.ToListAsync();
		}

		public async Task<IList<Category>> GetCategoryKeysAsync(int skip, int take, DataRequest<Category> request)
		{
			IQueryable<Category> items = GetCategories(request);

			return await items.Skip(skip).Take(take)
				.Select(category => new Category
				{
					CategoryID = category.CategoryID
				})
				.AsNoTracking()
				.ToListAsync();
		}

		private IQueryable<Category> GetCategories(DataRequest<Category> request, bool skipSorting = false)
		{
			IQueryable<Category> items = _universalDataSource.Categories;

			if (!string.IsNullOrEmpty(request.Query))
			{
				items = items.Where(category =>
					EF.Functions.Like(category.SearchTerms, "%" + request.Query + "%"));
			}

			if (request.Where != null)
			{
				items = items.Where(request.Where);
			}

			if (!skipSorting && request.OrderBys.Count != 0)
			{
				bool first = true;
				foreach (var (keySelector, orderBy) in request.OrderBys)
				{
					if (first)
					{
						items = orderBy == OrderBy.Desc
							? items.OrderByDescending(keySelector)
							: items.OrderBy(keySelector);
						first = false;
					}
					else
					{
						items = orderBy == OrderBy.Desc
							? ((IOrderedQueryable<Category>)items).ThenByDescending(keySelector)
							: ((IOrderedQueryable<Category>)items).ThenBy(keySelector);
					}
				}
			}

			return items;
		}

		public async Task<int> GetCategoriesCountAsync(DataRequest<Category> request)
		{
			return await GetCategories(request, true)
				.AsNoTracking()
				.CountAsync();
		}

		public async Task<int> UpdateCategoryAsync(Category entity)
		{
			if (entity.CategoryID > 0)
			{
				_universalDataSource.Entry(entity).State = EntityState.Modified;
			}
			else
			{
				entity.CategoryID = UIDGenerator.Next();
				entity.CreatedOn = DateTimeOffset.Now;
				_universalDataSource.Entry(entity).State = EntityState.Added;
			}

			entity.LastModifiedOn = DateTimeOffset.Now;
			entity.SearchTerms = entity.BuildSearchTerms();
			return await _universalDataSource.SaveChangesAsync();
		}

		public async Task<int> DeleteCategoriesAsync(params Category[] entities)
		{
			return await _universalDataSource.Categories
				.Where(category => entities.Contains(category))
				.ExecuteDeleteAsync();
		}
	}
}
