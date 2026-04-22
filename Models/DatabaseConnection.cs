using Microsoft.EntityFrameworkCore;

namespace StudentMangement.Models
{
    public class DatabaseConnection : DbContext
    {
        public DatabaseConnection(DbContextOptions options) : base(options)
        {
        }

        protected DatabaseConnection()
        {
        }

        public DbSet<admin> admin { get; set; }

        public DbSet<contact> contact { get; set; }

        public DbSet<allstudents> allstudents { get; set; }

        public DbSet<newfeepayment> newfeepayment { get; set; }

        public DbSet<batch> batch { get; set; }

        public DbSet<batchalloted> batchalloted { get; set; }

        public DbSet<Attendence> Attendence { get; set; }

        
    }
}
