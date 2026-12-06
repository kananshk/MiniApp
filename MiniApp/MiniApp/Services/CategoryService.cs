using MiniApp.Domain.Entities;
using MiniApp.Infrastructure;
using MiniApp.Services.Constants;
using MiniApp.Services.Exceptions;
using MiniApp.Services.Extensions;

namespace MiniApp.Services;

public sealed class CategoryService
{
	private readonly AppDbContext _context;

	public CategoryService(AppDbContext context)
	{
		_context = context;
	}

	public Category CreateCategory(string name)
	{
		ValidateName(name);

		var category = new Category
		{
			Id = _context.GetNextCategoryId(),
			Name = name.Trim(),
			CreatedDate = DateTime.Now
		};

		_context.Categories.Add(category);
		return category;
	}

	public Category UpdateCategory(int id, string name)
	{
		ValidateId(id);
		ValidateName(name);

		var category = GetCategoryById(id);
		category.Name = name.Trim();
		return category;
	}

	public void DeleteCategoryById(int id)
	{
		ValidateId(id);
		var category = GetCategoryById(id);

		if (_context.Products.Any(product => product.Category.Id == id))
		{
			throw new ConflictException("Kateqoriyaya bağlı məhsullar olduğu üçün silmək mümkün deyil.");
		}

		_context.Categories.Remove(category);
	}

	public Category GetCategoryById(int id)
	{
		ValidateId(id);
		return _context.Categories.FirstOrDefault(category => category.Id == id)
			?? throw new NotFoundException($"{id} Id-li kateqoriya tapılmadı.");
	}

	public IReadOnlyList<Category> SortCategoriesByName()
	{
		return _context.Categories
			.OrderBy(category => category.Name, StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	public IReadOnlyList<Category> SearchCategoriesByName(string searchText)
	{
		ValidateSearchText(searchText);
		return _context.Categories
			.Where(category => category.Name.ContainsIgnoreCase(searchText.Trim()))
			.OrderBy(category => category.Name, StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	public IReadOnlyList<Category> GetAllCategories()
	{
		return _context.Categories.ToList();
	}

	private static void ValidateName(string name)
	{
		if (name.IsNullOrWhiteSpace())
		{
			throw new ValidationException(ValidationMessages.EmptyName);
		}
	}

	private static void ValidateSearchText(string searchText)
	{
		if (searchText.IsNullOrWhiteSpace())
		{
			throw new ValidationException("Axtarış mətni boş ola bilməz.");
		}
	}

	private static void ValidateId(int id)
	{
		if (id <= 0)
		{
			throw new ValidationException(ValidationMessages.InvalidId);
		}
	}
}
