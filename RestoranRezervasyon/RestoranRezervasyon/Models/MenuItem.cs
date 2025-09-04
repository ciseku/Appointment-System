using System.ComponentModel.DataAnnotations;

namespace RestoranRezervasyon.Models
{
	public class MenuItem
	{
		public int Id { get; set; }

		[Required(ErrorMessage = "Yemek adı gereklidir")]
		[Display(Name = "Yemek Adı")]
		public string Name { get; set; }

		[Required(ErrorMessage = "Fiyat gereklidir")]
		[Range(0.01, 1000, ErrorMessage = "Geçerli bir fiyat giriniz")]
		[Display(Name = "Fiyat (₺)")]
		public decimal Price { get; set; }

		
		[Required(ErrorMessage ="Açıklama Gereklidir")]
		[Display(Name = "Açıklama")]
		public string Description { get; set; }

		[Display(Name = "Kategori")]
		[Required(ErrorMessage = "Kategori gereklidir")]
		public string Category { get; set; } // Başlangıç, Ana Yemek, Tatlı gibi

		[Display(Name = "Resim URL")]
		public string ImageUrl { get; set; } // Yemek resmi URL'si
	}
}
