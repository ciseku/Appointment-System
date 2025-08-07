using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using RestoranRezervasyon.Models;

namespace RestoranRezervasyon.Data
{
	public class ReservationDbContextFactory : IDesignTimeDbContextFactory<ReservationDbContext>
	{
		public ReservationDbContext CreateDbContext(string[] args)
		{
			var optionsBuilder = new DbContextOptionsBuilder<ReservationDbContext>();
			optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=ReservationDb;Trusted_Connection=True;");

			return new ReservationDbContext(optionsBuilder.Options);
		}
	}
}
