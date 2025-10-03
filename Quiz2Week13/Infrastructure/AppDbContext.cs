using Microsoft.EntityFrameworkCore;
using Quiz2Week13.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz2Week13.Infrastructure
{
   public class AppDbContext : DbContext
    {

        public DbSet<Card> Cards { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=Localhost;Database=MoneyTransfer;Integrated Security=true  ;TrustServerCertificate=true;");
            base.OnConfiguring(optionsBuilder);

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.SourceCard)
                .WithMany(c => c.SourceTransactions)
                .HasForeignKey(t => t.SourceCardId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.DestinationCard)
                .WithMany(c => c.DestinationTransactions)
                .HasForeignKey(t => t.DestinationCardId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<Card>().HasData(
                new Card { Id = 1, CardNumber = "1111222233334444", HolderName = "Ali", Balance = 5000, IsActive = true, Password = "1234" },
                new Card { Id = 2, CardNumber = "5555666677778888", HolderName = "Reza", Balance = 3000, IsActive = true, Password = "5678" }
            );
        }
    }
}
