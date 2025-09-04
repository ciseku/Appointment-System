using System;
using System.ComponentModel.DataAnnotations;

namespace RestoranRezervasyon.Models
{
	public class Reservation
	{
		public int Id { get; set; }

		[Required(ErrorMessage = "Ad - Soyad Alanı Boş Bırakılmaz.")]
		[Display(Name = "Ad - Soyad")]
		public string Name { get; set; }

		[Required(ErrorMessage = "Email Adresi Girilmelidir."), EmailAddress(ErrorMessage = "Geçerli bir email adresi giriniz.")]
		public string Email { get; set; }

		[Required(ErrorMessage = "Kişi Sayısı Seçilmelidir")]
		[Display(Name = "Kişi Sayısı")]
		public int NumberOfGuests { get; set; }

		[Required(ErrorMessage = "Tarih Seçilmelidir")]
		[Display(Name = "Rezervasyon Tarihi")]
		public DateTime ReservationDate { get; set; }

		[Required(ErrorMessage = "Saat Seçilmelidir")]
		[Display(Name = "Saat")]
		public string Time { get; set; }

		[Required(ErrorMessage ="Lütfen Not Giriniz")]
		[Display(Name = "Not")]
		public string Notes { get; set; }

		public string Status { get; set; } = "Bekliyor";

	}
}

