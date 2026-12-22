using System.Data.Entity;

namespace SonoraRecords.Models
{
    public class SonoraEntities : DbContext
    {
        public SonoraEntities() : base("name=SonoraEntities")
        {
            Database.SetInitializer<SonoraEntities>(null);
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<Song> Songs { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<TicketOrder> TicketOrders { get; set; }
    }
}
