using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TradingCoins.Persistence.DBModels;

namespace TradingCoins.Persistence.Contexts
{
    public class DataContext : DbContext
    {
        public DbSet<CustomerMessageDB> CustomerMessage { get; set; }

        public DbSet<CustomerWalletDB> CustomerWallet { get; set; }

        public DbSet<GridPositionDB> GridPosition { get; set; }

        public DbSet<GeneralHistoryDB> GeneralHistory { get; set; }

        public DbSet<SettingsItemDB> SettingsItem { get; set; }

        public DbSet<SolTokenDB> SolToken { get; set; }

        public DbSet<SolTokenExtraDataDB> SolTokenExtraData { get; set; }

        public DbSet<SolTokenSettingsDB> SolTokenSetting { get; set; }

        public DbSet<SolTokenPriceRangeDB> SolTokenPriceRange { get; set; }

        public DbSet<SolTransactionDB> SolTransaction { get; set; }

        public DbSet<SolTransactionDataDB> SolTransactionData { get; set; }

        public DbSet<SolTransactionHistoryDB> SolTransactionHistory { get; set; }

        public DataContext()
        {
        }

        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            if (!optionsBuilder.IsConfigured)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), @"../Server");

                IConfigurationRoot configuration = new ConfigurationBuilder()
                   .SetBasePath(path)
                   .AddJsonFile("appsettings.json")
                   .Build();
                var connectionString = configuration.GetConnectionString("SqlServer");
                optionsBuilder.UseSqlServer(connectionString);
            }

            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            /*GridPositionDB*/
            modelBuilder.Entity<GridPositionDB>()
                .HasIndex(v => new { v.Address, v.Status })
                .IsUnique(false);

            /*SolTokenDB*/
            modelBuilder.Entity<SolTokenDB>()
                .HasOne(v => v.SolTokenSettings)
                .WithOne(v => v.SolToken)
                .HasForeignKey<SolTokenSettingsDB>()
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SolTokenDB>()
                .HasOne(v => v.SolTokenPriceRange)
                .WithOne(v => v.SolToken)
                .HasForeignKey<SolTokenPriceRangeDB>()
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SolTokenDB>()
                .HasOne(v => v.LastSolTransaction)
                .WithOne()
                .HasForeignKey<SolTokenDB>(v => v.LastSolTransactionSignature)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SolTokenDB>()
                .HasOne<SolTransactionDB>()
                .WithOne()
                .HasForeignKey<SolTokenDB>(v => v.SuccessfulTransactionSignature)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            /*SolTransactionDB*/
            modelBuilder.Entity<SolTransactionDB>()
                .HasOne(v => v.SolTransactionData)
                .WithOne(v => v.SolTransaction)
                .HasForeignKey<SolTransactionDataDB>()
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SolTransactionDB>()
                .HasIndex(v => new { v.SolTransactionStatus, v.UpdateDT })
                .IsUnique(false);

            modelBuilder.Entity<SolTransactionDB>()
                .HasIndex(v => new { v.SolTransactionStatus })
                .IncludeProperties(v => new { v.InputAddress, v.OutputAddress, v.SolDiffRaw, v.UpdateDT })
                .IsUnique(false);

            /*SolTransactionHistoryDB*/
            modelBuilder.Entity<SolTransactionHistoryDB>()
                .HasIndex(v => new { v.CreateDT })
                .IsUnique(false);

            modelBuilder.Entity<SolTransactionHistoryDB>()
                .HasIndex(v => new { v.Status, v.CreateDT })
                .IncludeProperties(v => new { v.InputAddress, v.OutputAddress, v.SolDiffRaw })
                .IsUnique(false);
        }
    }
}