using Ai_saas_StartUp.Models;
using Microsoft.EntityFrameworkCore;

namespace Ai_saas_StartUp.Data
{
    public class DataContext : DbContext
    {

        public DbSet<User> user { get; set; }

        public DbSet<UserProfile> userProfiles { get; set; }

        public DbSet<Message> Messages { get; set; }

        public DbSet<MessageWrap> MessageWrap { get; set; }

        public DataContext(DbContextOptions<DataContext> options)
           : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseNpgsql(@"Host=ep-cool-rain-a89jdt6l-pooler.eastus2.azure.neon.tech; Database=ChatApp; Username=neondb_owner; Password=npg_M3LKP5DUIjtc; SSL Mode=VerifyFull; Channel Binding=Require;");



        }
    }
}
