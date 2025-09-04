using Microsoft.EntityFrameworkCore;

namespace RestoranRezervasyon.Models
{
	public class ReservationDbContext : DbContext
	{
		public ReservationDbContext(DbContextOptions<ReservationDbContext> options)
			: base(options)
		{
		}
		public DbSet<Reservation> Reservations { get; set; }
		public DbSet<MenuItem> MenuItems { get; set; }

	}
}
