using MiniApp.Domain.Entities;
using MiniApp.Infrastructure;
using MiniApp.Services.Constants;
using MiniApp.Services.Exceptions;
using MiniApp.Services.Extensions;

namespace MiniApp.Services;

public sealed class ProductService
{
	private readonly AppDbContext _context;
	private readonly CategoryService _categoryService;

	public ProductService(AppDbContext context, CategoryService categoryService)
	{
		_context = context;
		_categoryService = categoryService;
	}

	public Product CreateProduct(string name, int count, decimal price, int categoryId)
	{
		ValidateProduct(name, count, price);
		var category = _categoryService.GetCategoryById(categoryId);

		var product = new Product
		{
			Id = _context.GetNextProductId(),
			Name = name.Trim(),
			Count = count,
			Price = price,
			Category = category,
			CreatedDate = DateTime.Now
		};

		_context.Products.Add(product);
		return product;
	}

	public Product UpdateProduct(int id, string name, int count, decimal price, int categoryId)
	{
		ValidateId(id);
		ValidateProduct(name, count, price);
		var product = GetProductById(id);
		var category = _categoryService.GetCategoryById(categoryId);

		product.Name = name.Trim();
		product.Count = count;
		product.Price = price;
		product.Category = category;
		return product;
	}

	public void DeleteProductById(int id)
	{
		var product = GetProductById(id);
		_context.Products.Remove(product);
	}

	public Product GetProductById(int id)
	{
		ValidateId(id);
		return _context.Products.FirstOrDefault(product => product.Id == id)
			?? throw new NotFoundException($"{id} Id-li məhsul tapılmadı.");
	}

	public IReadOnlyList<Product> SearchProductsByName(string searchText)
	{
		ValidateSearchText(searchText);
		return _context.Products
			.Where(product => product.Name.ContainsIgnoreCase(searchText.Trim()))
			.OrderBy(product => product.Name, StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	public IReadOnlyList<Product> FilterProductsByCategoryName(string categoryName)
	{
		ValidateSearchText(categoryName);
		return _context.Products
			.Where(product => product.Category.Name.EqualsIgnoreCase(categoryName.Trim()))
			.OrderBy(product => product.Name, StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	public IReadOnlyList<Product> SortProductsByPrice()
	{
		return _context.Products
			.OrderBy(product => product.Price)
			.ThenBy(product => product.Name, StringComparer.OrdinalIgnoreCase)
			.ToList();
	}

	public IReadOnlyList<Product> GetAllProducts()
	{
		return _context.Products.ToList();
	}

	private static void ValidateProduct(string name, int count, decimal price)
	{
		if (name.IsNullOrWhiteSpace())
		{
			throw new ValidationException(ValidationMessages.EmptyName);
		}

		if (count < 0)
		{
			throw new ValidationException(ValidationMessages.InvalidCount);
		}

		if (price < 0)
		{
			throw new ValidationException(ValidationMessages.InvalidPrice);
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
