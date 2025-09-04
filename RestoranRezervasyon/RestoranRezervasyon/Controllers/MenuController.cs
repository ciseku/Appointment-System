
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using RestoranRezervasyon.Data;
using RestoranRezervasyon.Models;
using System.Threading.Tasks;

namespace RestoranRezervasyon.Controllers
{
	public class MenuController : Controller
	{
		private readonly ReservationDbContext _context;

		public MenuController(ReservationDbContext context)
		{
			_context = context;
		}


		// GET: Menu
		public async Task<IActionResult> Index()
		{
			var menuItems = await _context.MenuItems.ToListAsync();

			// Kategori sıralaması için manuel liste
			var categoryOrder = new List<string>
	{
		"Çorba", "Salata", "Meze", "Atıştırmalık",       // Başlangıçlar
        "Et Yemekleri", "Tavuk Yemekleri", "Balık & Deniz Ürünleri", "Vejetaryen / Vegan", // Ana Yemekler
        "Kek & Pasta", "Dondurma", "Meyve Tabağı",       // Tatlılar
        "Alkolsüz İçecek", "Alkollü İçecek", "Kahve & Çay" // İçecekler
    };

			// Kategorilere göre gruplama ve özel sıraya göre sıralama
			var groupedMenu = menuItems
				.GroupBy(m => m.Category)
				.OrderBy(g => categoryOrder.IndexOf(g.Key))
				.ToList();

			return View(groupedMenu);
		}


		// GET: Menu/Create
		public IActionResult Create()
		{
			// Sadece admin giriş yapmışsa erişebilir
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
			{
				return RedirectToAction("Login", "Account");
			}
			return View();
		}
	
		// POST: Menu/Create

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(MenuItem menuItem, IFormFile imageFile)
		{
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
				return RedirectToAction("Login", "Account");

			if (imageFile == null || imageFile.Length == 0)
			{
				ModelState.AddModelError("", "Görsel gereklidir.");
				return View(menuItem);
			}

			// Dosya yükleme
			var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
			if (!Directory.Exists(uploadFolder))
				Directory.CreateDirectory(uploadFolder);

			var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
			var filePath = Path.Combine(uploadFolder, fileName);

			using (var stream = new FileStream(filePath, FileMode.Create))
			{
				await imageFile.CopyToAsync(stream);
			}

			menuItem.ImageUrl = "/images/" + fileName;

			_context.MenuItems.Add(menuItem);
			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));
		}

		// GET: Menu/Edit/5
		public async Task<IActionResult> Edit(int? id)
		{
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
				return RedirectToAction("Login", "Account");

			if (id == null)
				return NotFound();

			var menuItem = await _context.MenuItems.FindAsync(id);
			if (menuItem == null)
				return NotFound();

			return View(menuItem);
		}

		// POST: Menu/Edit/5 (Düzenlemek için)

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(MenuItem menuItem, IFormFile imageFile)
		{
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
				return RedirectToAction("Login", "Account");

			var existingItem = await _context.MenuItems.FindAsync(menuItem.Id);
			if (existingItem == null)
				return NotFound();

			existingItem.Name = menuItem.Name;
			existingItem.Price = menuItem.Price;
			existingItem.Description = menuItem.Description;
			existingItem.Category = menuItem.Category;

			if (imageFile != null && imageFile.Length > 0)
			{
				var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
				if (!Directory.Exists(uploadFolder))
					Directory.CreateDirectory(uploadFolder);

				var fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName);
				var filePath = Path.Combine(uploadFolder, fileName);

				using (var stream = new FileStream(filePath, FileMode.Create))
				{
					await imageFile.CopyToAsync(stream);
				}

				existingItem.ImageUrl = "/images/" + fileName;
			}

			await _context.SaveChangesAsync();

			return RedirectToAction(nameof(Index));
		}




		// GET: Menu/Delete/5
		public async Task<IActionResult> Delete(int? id)
		{
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
				return RedirectToAction("Login", "Account");

			if (id == null)
				return NotFound();

			var menuItem = await _context.MenuItems
				.FirstOrDefaultAsync(m => m.Id == id);

			if (menuItem == null)
				return NotFound();

			return View(menuItem);
		}

		// POST: Menu/Delete/5
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
				return RedirectToAction("Login", "Account");

			var menuItem = await _context.MenuItems.FindAsync(id);
			if (menuItem != null)
			{
				_context.MenuItems.Remove(menuItem);
				await _context.SaveChangesAsync();
			}
			return RedirectToAction(nameof(Index));
		}


	}
}
