using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;


namespace RestoranRezervasyon.Controllers
{
	public class AccountController : Controller
	{
		// GET: Account/Login
		public IActionResult Login()
		{
			return View();
		}
		//Post: Account/Login
		[HttpPost] 
		public IActionResult Login(string username, string password)
		{
			// kullanıcı doğrulama işlemi
			if (username == "admin" && password == "admin123")
			{
				HttpContext.Session.SetString("AdminUser", username); //kullanıcı adını session'a kaydet
				return RedirectToAction("Index", "Reservation"); // Rezervasyon controllerındaki index viewa yönlendir
			}
			ViewBag.ErrorMessage = "Kullanıcı adı veya şifre yanlış.";
			return View();
		}
	
		public IActionResult Logout()
		{
			HttpContext.Session.Remove("AdminUser");
			return RedirectToAction("Login");
		}
	}
}
