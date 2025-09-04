using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestoranRezervasyon.Models;
using System.Threading.Tasks;

namespace RestoranRezervasyon.Controllers
{
	public class ReservationController : Controller
	{
		private readonly ReservationDbContext _context;

		public ReservationController(ReservationDbContext context)
		{
			_context = context;
		}

		// GET: Reservation/Create
		public IActionResult Create()
		{
			return View();
		}

		// POST: Reservation/Create
		[HttpPost]
		[ValidateAntiForgeryToken] //güvenlik için
		public async Task<IActionResult> Create(Reservation reservation)
		{
			DateTime today = DateTime.Today;
			DateTime maxDate = today.AddMonths(1);

			// Tarih kontrolü
			if (reservation.ReservationDate < today)
			{
				ModelState.AddModelError("ReservationDate", "Geçmiş tarihe rezervasyon yapılamaz.");
			}
			else if (reservation.ReservationDate > maxDate)
			{
				ModelState.AddModelError("ReservationDate", "Rezervasyon en fazla 1 ay sonrasına yapılabilir.");
			}

			// Saat kontrolü (Time stringinden)
			if (!TimeSpan.TryParse(reservation.Time, out TimeSpan reservationTime))
			{
				ModelState.AddModelError("Time", "Geçerli bir saat giriniz.");
			}
			else
			{
				TimeSpan start = new TimeSpan(9, 0, 0);
				TimeSpan end = new TimeSpan(23, 0, 0);

				if (reservationTime < start || reservationTime > end)
				{
					ModelState.AddModelError("Time", "Rezervasyon yalnızca 09:00 - 23:00 saatleri arasında yapılabilir.");
				}
			}

			if (ModelState.IsValid)
			{
				_context.Reservations.Add(reservation);
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}

			return View(reservation);
		}



		public async Task<IActionResult> Index(string searchString, DateTime? reservationDate)
		{
			var reservations = from r in _context.Reservations
							   select r;

			if (!string.IsNullOrEmpty(searchString))
			{
				reservations = reservations.Where(r => r.Name.Contains(searchString));
			}

			if (reservationDate.HasValue)
			{
				reservations = reservations.Where(r => r.ReservationDate.Date == reservationDate.Value.Date);
			}

			ViewData["CurrentFilter"] = searchString;
			ViewData["ReservationDate"] = reservationDate?.ToString("yyyy-MM-dd");

			return View(await reservations.ToListAsync());
		}




		// GET: Reservation/Edit/5
		public async Task<IActionResult> Edit(int? id)
		{
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
			{
				return RedirectToAction("Login", "Account");
			}

			if (id == null) return NotFound();

			var reservation = await _context.Reservations.FindAsync(id);
			if (reservation == null) return NotFound();

			return View(reservation);
		}

		// POST: Reservation/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, Reservation reservation)
		{
			if (id != reservation.Id) return NotFound();

			DateTime today = DateTime.Today;
			DateTime maxDate = today.AddMonths(1);

			if (reservation.ReservationDate < today)
			{
				ModelState.AddModelError("ReservationDate", "Geçmiş tarihe rezervasyon yapılamaz.");
			}
			else if (reservation.ReservationDate > maxDate)
			{
				ModelState.AddModelError("ReservationDate", "Rezervasyon en fazla 1 ay sonrasına yapılabilir.");
			}

			if (!TimeSpan.TryParse(reservation.Time, out TimeSpan reservationTime))
			{
				ModelState.AddModelError("Time", "Geçerli bir saat giriniz.");
			}
			else
			{
				TimeSpan start = new TimeSpan(9, 0, 0);
				TimeSpan end = new TimeSpan(23, 0, 0);

				if (reservationTime < start || reservationTime > end)
				{
					ModelState.AddModelError("Time", "Rezervasyon yalnızca 09:00 - 23:00 saatleri arasında yapılabilir.");
				}
			}

			if (ModelState.IsValid)
			{
				_context.Update(reservation);
				await _context.SaveChangesAsync();
				return RedirectToAction(nameof(Index));
			}

			return View(reservation);
		}


		// GET: Reservation/Delete/5
		public async Task<IActionResult> Delete(int? id)
		{
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
			{
				return RedirectToAction("Login", "Account");
			}

			if (id == null) return NotFound();

			var reservation = await _context.Reservations.FirstOrDefaultAsync(m => m.Id == id);
			if (reservation == null) return NotFound();

			return View(reservation);
		}

		// POST: Reservation/Delete/5
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(int id)
		{
			if (string.IsNullOrEmpty(HttpContext.Session.GetString("AdminUser")))
			{
				return RedirectToAction("Login", "Account");
			}

			var reservation = await _context.Reservations.FindAsync(id);
			if (reservation != null)
			{
				_context.Reservations.Remove(reservation);
				await _context.SaveChangesAsync();
			}

			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		public async Task<IActionResult> Approve(int id)
		{
			var reservation = await _context.Reservations.FindAsync(id);
			if (reservation == null)
				return NotFound();

			reservation.Status = "Onaylandı";
			await _context.SaveChangesAsync();

			return RedirectToAction("Index");
		}

	}
}
