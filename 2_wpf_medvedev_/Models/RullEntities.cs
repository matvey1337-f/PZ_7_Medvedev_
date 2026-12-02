using System.Data.Entity;

namespace _2_wpf_medvedev_.Models
{
    public class RullEntities : DbContext
    {
        public RullEntities() : base("name=RullEntities")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<LoginHistory> LoginHistories { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasKey(u => u.ID_User);
            modelBuilder.Entity<LoginHistory>().HasKey(h => h.ID_Login_History);
        }
    }
}