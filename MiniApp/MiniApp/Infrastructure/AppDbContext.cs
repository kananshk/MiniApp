using MiniApp.Domain.Entities;

namespace MiniApp.Infrastructure;

public sealed class AppDbContext
{
	private int _nextCategoryId = 1;
	private int _nextProductId = 1;

	public List<Category> Categories { get; } = [];
	public List<Product> Products { get; } = [];

	public int GetNextCategoryId() => _nextCategoryId++;

	public int GetNextProductId() => _nextProductId++;
}
