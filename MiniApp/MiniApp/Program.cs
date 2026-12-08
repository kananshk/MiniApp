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
		Console.Title = "Shop Application";
		Console.CursorVisible = true;

		while (true)
		{
			PrintMenu();
			var choice = ReadInt("Seçiminiz: ");

			if (choice == 0)
			{
				WriteMessage("Proqramdan çıxıldı.", ConsoleColor.Yellow);
				return;
			}

			try
			{
				Execute(choice);
			}
			catch (ShopException exception)
			{
				WriteMessage($"Xəta: {exception.Message}", ConsoleColor.Red);
			}
			catch (Exception exception)
			{
				WriteMessage($"Gözlənilməyən xəta: {exception.Message}", ConsoleColor.Red);
			}

			WriteMessage("\nDavam etmək üçün Enter düyməsini basın...", ConsoleColor.DarkGray);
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
		WriteMessage($"Kateqoriya yaradıldı. Id: {category.Id}", ConsoleColor.Green);
	}

	private void UpdateCategory()
	{
		var category = _categoryService.UpdateCategory(ReadId(), ReadText("Yeni ad: "));
		WriteMessage($"Kateqoriya yeniləndi. Id: {category.Id}", ConsoleColor.Green);
	}

	private void DeleteCategory()
	{
		_categoryService.DeleteCategoryById(ReadId());
		WriteMessage("Kateqoriya silindi.", ConsoleColor.Green);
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
		WriteMessage($"Məhsul yaradıldı. Id: {product.Id}", ConsoleColor.Green);
	}

	private void UpdateProduct()
	{
		var product = _productService.UpdateProduct(
			ReadId(),
			ReadText("Yeni ad: "),
			ReadNonNegativeInt("Yeni say: "),
			ReadNonNegativeDecimal("Yeni qiymət: "),
			ReadId("Yeni kateqoriya Id: "));
		WriteMessage($"Məhsul yeniləndi. Id: {product.Id}", ConsoleColor.Green);
	}

	private static void PrintMenu()
	{
		Console.Clear();

		Console.ForegroundColor = ConsoleColor.Cyan;
		Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
		Console.WriteLine("║                 S H O P   A P P                          ║");
		Console.WriteLine("║              Məhsul idarəetmə sistemi                    ║");
		Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
		Console.ResetColor();
		Console.WriteLine();

		Console.ForegroundColor = ConsoleColor.DarkYellow;
		Console.WriteLine("                KATEQORİYA ƏMƏLİYYATLARI");
		Console.ResetColor();
		WriteMenuItem("1", "Kateqoriya yarat");
		WriteMenuItem("2", "Kateqoriyanı yenilə");
		WriteMenuItem("3", "Kateqoriyanı Id ilə sil");
		WriteMenuItem("4", "Kateqoriyanı Id ilə göstər");
		WriteMenuItem("5", "Kateqoriyaları ada görə sırala");
		WriteMenuItem("6", "Kateqoriyaları ada görə axtar");
		WriteMenuItem("7", "Bütün kateqoriyaları göstər");

		Console.WriteLine();
		Console.ForegroundColor = ConsoleColor.DarkGreen;
		Console.WriteLine("                MƏHSUL ƏMƏLİYYATLARI");
		Console.ResetColor();
		WriteMenuItem("8", "Məhsul yarat");
		WriteMenuItem("9", "Məhsulu yenilə");
		WriteMenuItem("10", "Məhsulu Id ilə sil");
		WriteMenuItem("11", "Məhsulu Id ilə göstər");
		WriteMenuItem("12", "Məhsulları ada görə axtar");
		WriteMenuItem("13", "Məhsulları kateqoriyaya görə filtrlə");
		WriteMenuItem("14", "Məhsulları qiymətə görə sırala");
		WriteMenuItem("15", "Bütün məhsulları göstər");

		Console.WriteLine();
		Console.ForegroundColor = ConsoleColor.Yellow;
		Console.WriteLine("                0. Çıxış");
		Console.ResetColor();
		Console.WriteLine();
	}

	private static void WriteMenuItem(string number, string text)
	{
		Console.ForegroundColor = ConsoleColor.White;
		Console.Write("  [");
		Console.ForegroundColor = ConsoleColor.Cyan;
		Console.Write(number);
		Console.ForegroundColor = ConsoleColor.White;
		Console.WriteLine($"] {text}");
		Console.ResetColor();
	}

	private static string ReadText(string prompt)
	{
		Console.ForegroundColor = ConsoleColor.Magenta;
		Console.Write(prompt);
		Console.ResetColor();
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

			WriteMessage("Düzgün tam ədəd daxil edin.", ConsoleColor.Red);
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
			WriteMessage("Dəyər mənfi ola bilməz.", ConsoleColor.Red);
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
			WriteMessage("Sıfır və ya müsbət qiymət daxil edin.", ConsoleColor.Red);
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
		Console.ForegroundColor = ConsoleColor.DarkYellow;
		Console.WriteLine($"Id: {category.Id} | Ad: {category.Name} | Yaradılma tarixi: {category.CreatedDate:dd.MM.yyyy HH:mm:ss}");
		Console.ResetColor();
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
		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine($"Id: {product.Id} | Ad: {product.Name} | Say: {product.Count} | Qiymət: {product.Price:0.00} | Kateqoriya: {product.Category.Name} | Yaradılma tarixi: {product.CreatedDate:dd.MM.yyyy HH:mm:ss}");
		Console.ResetColor();
	}

	private static void WriteMessage(string message, ConsoleColor color)
	{
		Console.ForegroundColor = color;
		Console.WriteLine(message);
		Console.ResetColor();
	}
}
