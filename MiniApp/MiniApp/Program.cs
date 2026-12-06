using System.Text;
using MiniApp.Domain.Entities;
using MiniApp.Infrastructure;
using MiniApp.Services;
using MiniApp.Services.Exceptions;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var context = new AppDbContext();
var categoryService = new CategoryService(context);
var productService = new ProductService(context, categoryService);
var menu = new ConsoleMenu(categoryService, productService);
menu.Run();

internal sealed class ConsoleMenu
{
	private readonly CategoryService _categoryService;
	private readonly ProductService _productService;

	public ConsoleMenu(CategoryService categoryService, ProductService productService)
	{
		_categoryService = categoryService;
		_productService = productService;
	}

	public void Run()
	{
		while (true)
		{
			PrintMenu();
			var choice = ReadInt("Seçiminiz: ");

			if (choice == 0)
			{
				Console.WriteLine("Proqramdan çıxıldı.");
				return;
			}

			try
			{
				Execute(choice);
			}
			catch (ShopException exception)
			{
				Console.WriteLine($"Xəta: {exception.Message}");
			}
			catch (Exception exception)
			{
				Console.WriteLine($"Gözlənilməyən xəta: {exception.Message}");
			}

			Console.WriteLine("\nDavam etmək üçün Enter düyməsini basın...");
			Console.ReadLine();
		}
	}

	private void Execute(int choice)
	{
		switch (choice)
		{
			case 1:
				CreateCategory();
				break;
			case 2:
				UpdateCategory();
				break;
			case 3:
				DeleteCategory();
				break;
			case 4:
				ShowCategory();
				break;
			case 5:
				PrintCategories(_categoryService.SortCategoriesByName());
				break;
			case 6:
				PrintCategories(_categoryService.SearchCategoriesByName(ReadText("Axtarış mətni: ")));
				break;
			case 7:
				PrintCategories(_categoryService.GetAllCategories());
				break;
			case 8:
				CreateProduct();
				break;
			case 9:
				UpdateProduct();
				break;
			case 10:
				_productService.DeleteProductById(ReadId());
				Console.WriteLine("Məhsul silindi.");
				break;
			case 11:
				PrintProduct(_productService.GetProductById(ReadId()));
				break;
			case 12:
				PrintProducts(_productService.SearchProductsByName(ReadText("Axtarış mətni: ")));
				break;
			case 13:
				PrintProducts(_productService.FilterProductsByCategoryName(ReadText("Kateqoriya adı: ")));
				break;
			case 14:
				PrintProducts(_productService.SortProductsByPrice());
				break;
			case 15:
				PrintProducts(_productService.GetAllProducts());
				break;
			default:
				Console.WriteLine("1-15 aralığında seçim və ya çıxış üçün 0 daxil edin.");
				break;
		}
	}

	private void CreateCategory()
	{
		var category = _categoryService.CreateCategory(ReadText("Kateqoriya adı: "));
		Console.WriteLine($"Kateqoriya yaradıldı. Id: {category.Id}");
	}

	private void UpdateCategory()
	{
		var category = _categoryService.UpdateCategory(ReadId(), ReadText("Yeni ad: "));
		Console.WriteLine($"Kateqoriya yeniləndi. Id: {category.Id}");
	}

	private void DeleteCategory()
	{
		_categoryService.DeleteCategoryById(ReadId());
		Console.WriteLine("Kateqoriya silindi.");
	}

	private void ShowCategory()
	{
		var category = _categoryService.GetCategoryById(ReadId());
		PrintCategory(category);
	}

	private void CreateProduct()
	{
		var product = _productService.CreateProduct(
			ReadText("Məhsul adı: "),
			ReadNonNegativeInt("Say: "),
			ReadNonNegativeDecimal("Qiymət: "),
			ReadId("Kateqoriya Id: "));
		Console.WriteLine($"Məhsul yaradıldı. Id: {product.Id}");
	}

	private void UpdateProduct()
	{
		var product = _productService.UpdateProduct(
			ReadId(),
			ReadText("Yeni ad: "),
			ReadNonNegativeInt("Yeni say: "),
			ReadNonNegativeDecimal("Yeni qiymət: "),
			ReadId("Yeni kateqoriya Id: "));
		Console.WriteLine($"Məhsul yeniləndi. Id: {product.Id}");
	}

	private static void PrintMenu()
	{
		Console.Clear();
		Console.WriteLine("=== SHOP APPLICATION ===");
		Console.WriteLine("1. Kateqoriya yarat");
		Console.WriteLine("2. Kateqoriyanı yenilə");
		Console.WriteLine("3. Kateqoriyanı Id ilə sil");
		Console.WriteLine("4. Kateqoriyanı Id ilə göstər");
		Console.WriteLine("5. Kateqoriyaları ada görə sırala");
		Console.WriteLine("6. Kateqoriyaları ada görə axtar");
		Console.WriteLine("7. Bütün kateqoriyaları göstər");
		Console.WriteLine("8. Məhsul yarat");
		Console.WriteLine("9. Məhsulu yenilə");
		Console.WriteLine("10. Məhsulu Id ilə sil");
		Console.WriteLine("11. Məhsulu Id ilə göstər");
		Console.WriteLine("12. Məhsulları ada görə axtar");
		Console.WriteLine("13. Məhsulları kateqoriyaya görə filtrlə");
		Console.WriteLine("14. Məhsulları qiymətə görə sırala");
		Console.WriteLine("15. Bütün məhsulları göstər");
		Console.WriteLine("0. Çıxış");
	}

	private static string ReadText(string prompt)
	{
		Console.Write(prompt);
		return Console.ReadLine() ?? string.Empty;
	}

	private static int ReadId(string prompt = "Id: ")
	{
		return ReadInt(prompt);
	}

	private static int ReadInt(string prompt)
	{
		while (true)
		{
			if (int.TryParse(ReadText(prompt), out var value))
			{
				return value;
			}

			Console.WriteLine("Düzgün tam ədəd daxil edin.");
		}
	}

	private static int ReadNonNegativeInt(string prompt)
	{
		while (true)
		{
			var value = ReadInt(prompt);
			if (value >= 0)
			{
				return value;
			}
			Console.WriteLine("Dəyər mənfi ola bilməz.");
		}
	}

	private static decimal ReadNonNegativeDecimal(string prompt)
	{
		while (true)
		{
			if (decimal.TryParse(ReadText(prompt), out var value) && value >= 0)
			{
				return value;
			}
			Console.WriteLine("Sıfır və ya müsbət qiymət daxil edin.");
		}
	}

	private static void PrintCategories(IReadOnlyList<Category> categories)
	{
		if (categories.Count == 0)
		{
			Console.WriteLine("Kateqoriya tapılmadı.");
			return;
		}

		foreach (var category in categories)
		{
			PrintCategory(category);
		}
	}

	private static void PrintCategory(Category category)
	{
		Console.WriteLine($"Id: {category.Id} | Ad: {category.Name} | Yaradılma tarixi: {category.CreatedDate:dd.MM.yyyy HH:mm:ss}");
	}

	private static void PrintProducts(IReadOnlyList<Product> products)
	{
		if (products.Count == 0)
		{
			Console.WriteLine("Məhsul tapılmadı.");
			return;
		}

		foreach (var product in products)
		{
			PrintProduct(product);
		}
	}

	private static void PrintProduct(Product product)
	{
		Console.WriteLine($"Id: {product.Id} | Ad: {product.Name} | Say: {product.Count} | Qiymət: {product.Price:0.00} | Kateqoriya: {product.Category.Name} | Yaradılma tarixi: {product.CreatedDate:dd.MM.yyyy HH:mm:ss}");
	}
}
